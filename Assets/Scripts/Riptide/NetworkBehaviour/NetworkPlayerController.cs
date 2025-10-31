using UnityEngine;
using Riptide;
using MyExtensions;

[RequireComponent(typeof(Player))]
[RequireComponent(typeof(Rigidbody))]
public class NetworkPlayerController : NetworkBehaviour
{
    /// <summary>
    /// Timers
    /// </summary>
    private CountdownTimer fireTimer;
    private CountdownTimer reloadTimer;
    private CountdownTimer recoilTimer;

    /// <summary>
    /// Controller Movement
    /// </summary>
    private const float rotationSpeed = 500f;
    private const float movementSpeed = 150f;

    /// <summary>
    /// Weapon
    /// </summary>
    private WeaponManager weaponManager;

    private CameraManager cameraManager;

    private const int BUFFER_SIZE = 512;
    private StatePayload[] clientStateBuffer = new StatePayload[BUFFER_SIZE];
    private InputPayload[] clientInputBuffer = new InputPayload[BUFFER_SIZE];
    private StatePayload LatestServerState = new StatePayload();

    private Rigidbody rb;
    private Player player;
    private Animator animator;

    private float directionRotationY;
    private float originalCamAngle;
    private float camTargetRecoilY;
    private float recoilYVelocity;
    private float recoilYReturnVelocity;
    private RecoilState recoilState = RecoilState.None;
    private Vector3 direction;
    private Vector3 movementDirection;
    private bool isFire;
    private bool isReload;

    private Transform mainCam;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        player = GetComponent<Player>();
        animator = GetComponent<Animator>();
        cameraManager = GetComponentInChildren<CameraManager>();
        weaponManager = GetComponent<WeaponManager>();
    }

    void OnEnable()
    {        
        SetNewServerTick(NetworkManager.SERVER_TICK_RATE);

        FinishNetworkUpdate = () => { if (LatestServerState != null || transform.position == Vector3.zero) HandleServerReconciliation(); };

        player.SetControllerPlayer += OnSetControllerPlayer;

        //Handle Timers
        fireTimer = new CountdownTimer (weaponManager.Weapon.FireRate);
        reloadTimer = new CountdownTimer (weaponManager.Weapon.ReloadTime);
        recoilTimer = new CountdownTimer (weaponManager.Weapon.RecoilTime);
        recoilTimer.OnTimerStart += OnStartRecoil;
        recoilTimer.OnTimerTick += HandleRecoil;

        BeforeNetworkTick = OnBeforeNetworkTick;
    }

    void OnDisable()
    {
        player.SetControllerPlayer -= OnSetControllerPlayer;
        
        if (InputReader.Singleton != null) InputReader.Singleton.FireInput -= OnFire;
        if (InputReader.Singleton != null) InputReader.Singleton.ReloadInput -= OnReload;

        recoilTimer.OnTimerStart -= OnStartRecoil;
        recoilTimer.OnTimerTick -= HandleRecoil;
    }

    void Start()
    {
        directionRotationY = transform.localRotation.eulerAngles.y;
        recoilState = RecoilState.None;
    }

    protected override void NetworkUpdate()
    {
        if (player.playerMode == PlayerMode.Controller && player.isLocalPlayer)
            HandlePrediction();
        
        if (player.playerMode == PlayerMode.Controller && !player.isLocalPlayer)
        {
            cameraManager.SetCameraRotation(LatestServerState.cameraRotationX);
            rb.MovePosition(LatestServerState.position);
            rb.MoveRotation(LatestServerState.rotation);
            rb.velocity = LatestServerState.velocity;
            rb.angularVelocity = LatestServerState.angularVelocity;
        }
    }

    void OnBeforeNetworkTick()
    {
        cameraManager.SetCameraRotation(InputReader.Singleton.LookInput, 70f);

        directionRotationY += InputReader.Singleton.LookInput.x * Time.deltaTime;

        HandleTimers();
    }

    void OnSetControllerPlayer(bool isLocalPlayer)
    {
        if (player.playerMode == PlayerMode.Controller && isLocalPlayer)
        {
            if (InputReader.Singleton == null)
                gameObject.AddComponent<InputReader>();
            
            InputReader.Singleton.FireInput += OnFire;
            InputReader.Singleton.ReloadInput += OnReload;

            mainCam = Camera.main.transform;
            cameraManager.SetCamPosition(transform, mainCam, 0.085f, 1.5f, 0.2f);
            mainCam.SetParent(cameraManager.transform);
            weaponManager.WeaponInstance.transform.SetParent(cameraManager.transform);
        }
        
        if (player.playerMode == PlayerMode.Controller && !isLocalPlayer)
        {
            rb.freezeRotation = true;
            cameraManager.SetCamPosition(transform, null, 0.085f, 1.5f, 0.2f);
            weaponManager.WeaponInstance.transform.SetParent(cameraManager.transform);
        }
    }

    void HandleServerReconciliation()
    {
        int serverBufferIndex = LatestServerState.Tick % BUFFER_SIZE;

        if (clientStateBuffer[serverBufferIndex] == null) return;
        
        float positionError = 0;
        float rotationError = 0;
        PredictionError predictionError = PredictionError.None;
        CalculateError(ref positionError, ref rotationError, ref predictionError, serverBufferIndex);

        switch (predictionError)
        {
            case PredictionError.None:
                break;
            case PredictionError.TinyError:
                SetPredictionCorrection();
                break;
            case PredictionError.MediumError:
                SetPredictionCorrection(2f, 4f);
                break;
            case PredictionError.MajorError:
                SetPredictionCorrection(4f, 16f);
                break;
            case PredictionError.Cheating:
                SetPredictionCorrection(16f, 32f);
                break;
        }

        {
            //Update to latest Server State
            clientStateBuffer[serverBufferIndex] = LatestServerState;

            //Now resimulate rest of the ticks from current tick on client side
            int tickToProcess = LatestServerState.Tick + 1;

            //Resimulate all ticks between rewound tick to current tick, and send redundant input to server
            while (tickToProcess < currentTick)
            {
                int bufferIndex = tickToProcess % BUFFER_SIZE;
                clientStateBuffer[bufferIndex] = RewindState(tickToProcess);
                clientStateBuffer[bufferIndex] = HandleInput(ref clientInputBuffer[bufferIndex]);
                
                SendInput(clientInputBuffer[bufferIndex]);

                ++tickToProcess;
            }
        }
    }

    void CalculateError(ref float positionError, ref float rotationError, ref PredictionError predictionError, int? serverBufferIndex)
    {
        float cheatingThreshold = 2f;

        if (serverBufferIndex == null) return;

        if (serverBufferIndex != null)
        {
            positionError = Vector3.Distance(LatestServerState.position, clientStateBuffer[(int)serverBufferIndex].position);
            rotationError = Quaternion.Angle(LatestServerState.rotation, clientStateBuffer[(int)serverBufferIndex].rotation);
        }

        if (0.01f > positionError && positionError >= 0.00000001f|| 0.1f > rotationError && rotationError >= 0.0001f)
            predictionError = PredictionError.TinyError;
        else if (0.05 > positionError && positionError >= 0.01f|| 1f > rotationError && rotationError >= 0.1f)
            predictionError = PredictionError.MediumError;
        else if (cheatingThreshold > positionError && positionError >= 0.05f|| cheatingThreshold > rotationError && rotationError >= 1f)
            predictionError = PredictionError.MajorError;
        else if (positionError >= cheatingThreshold || rotationError >= cheatingThreshold)
            predictionError = PredictionError.Cheating;
        else predictionError = PredictionError.None;
    }

    void SetPredictionCorrection(float posCorrectionSpeed = 1f, float rotCorrectionSpeed = 1f)
    {
        //Rewind & Replay
        rb.position = Vector3.Lerp(rb.position, LatestServerState.position, ServerTickTime * posCorrectionSpeed);
        if (rb.rotation != Quaternion.identity)
            rb.rotation = Quaternion.Lerp(rb.rotation, LatestServerState.rotation, ServerTickTime * rotCorrectionSpeed);
        rb.velocity = LatestServerState.velocity;
        rb.angularVelocity = LatestServerState.angularVelocity;
    }

    StatePayload RewindState(int rewindTick)
    {
        return new StatePayload
        {
            position = rb.position,
            rotation = rb.rotation,
            velocity = rb.velocity,
            angularVelocity = rb.angularVelocity,
            Tick = rewindTick,
        };
    }

    void HandlePrediction()
    {
        int bufferIndex = currentTick % BUFFER_SIZE;

        InputPayload inputPayload = new InputPayload();
        clientStateBuffer[bufferIndex] = HandleInput(ref inputPayload);
        clientInputBuffer[bufferIndex] = inputPayload;

        Physics.Simulate(ServerTickTime);

        SendInput(inputPayload);
    }

    void SendInput(InputPayload inputPayload)
    {
        Message message = Message.Create(MessageSendMode.Unreliable, ClientToServerID.Input);
        message.AddFloat(inputPayload.cameraRotationX);
        message.AddFloat(inputPayload.directionRotationY);
        message.AddVector3(inputPayload.movementDirection);
        message.AddBool(inputPayload.isFire);
        message.AddBool(inputPayload.isReload);
        message.AddInt(inputPayload.Tick);
        NetworkManager.Singleton.Client.Send(message);
    }

    StatePayload HandleInput(ref InputPayload inputPayload)
    {
        HandleDirection();

        weaponManager.SwayWeapon(InputReader.Singleton.LookInput);

        HandleFire();

        HandleReload();

        inputPayload.FromClientId = player.Id;
        inputPayload.cameraRotationX = cameraManager.cameraRotationX;
        inputPayload.directionRotationY = directionRotationY;
        inputPayload.movementDirection = movementDirection;
        inputPayload.isFire = isFire;
        inputPayload.isReload = isReload;
        inputPayload.Tick = currentTick;
        
        HandleMovement();

        return new StatePayload()
        {
            Tick = inputPayload.Tick,
            position = rb.position,
            rotation = rb.rotation,
            velocity = rb.velocity,
            angularVelocity = rb.angularVelocity,
        };
    }

    void HandleFire()
    {
        if (!isFire) return;
        
        UnityEngine.Pool.ObjectPool<Bullet> bulletPool = weaponManager.Pool;

        if (bulletPool == null) return;

        if (weaponManager.CurrentAmmo > 0 && weaponManager.CurrentAmmo <= weaponManager.Weapon.MaxAmmo && !fireTimer.IsRunning && !reloadTimer.IsRunning)
        {
            fireTimer.Start();

            Bullet bullet = weaponManager.Pool.Get();
            if (bullet == null) return;

            Transform bulletSpawnPoint = weaponManager.WeaponInstance.transform.Find("BulletSpawnPoint");
            bullet.transform.SetPositionAndRotation(bulletSpawnPoint.position, bulletSpawnPoint.rotation);
            Vector3 bulletVelocity = bulletSpawnPoint.forward * weaponManager.Weapon.Speed;

            bullet.rb.AddForce(bulletVelocity, ForceMode.Acceleration);

            weaponManager.UpdateCurrentAmmo();

            recoilTimer.Restart();
        }
    }

    void OnStartRecoil()
    {
        originalCamAngle = cameraManager.CalculateRecoilWithOriginalAngle(ref camTargetRecoilY, weaponManager.Weapon.RecoilY);

        recoilState = RecoilState.Recoiling;
    }

    void HandleRecoil()
    {
        float currentRotation;
        switch (recoilState)
        {
            case RecoilState.Recoiling:
                currentRotation = cameraManager.RecoilCamera(camTargetRecoilY, recoilYVelocity, 0.8f * Time.deltaTime);
                weaponManager.HandleRecoil(-weaponManager.Weapon.RecoilY, 0.8f * Time.deltaTime);
                if (Mathf.Abs(camTargetRecoilY - currentRotation) < 0.01f)
                    recoilState = RecoilState.Recovering;
                break;

            case RecoilState.Recovering:
                currentRotation = cameraManager.RecoilCamera(originalCamAngle, recoilYReturnVelocity, 10f * Time.deltaTime);
                weaponManager.HandleRecoil(0f, 20f * Time.deltaTime);
                if (Mathf.Abs(originalCamAngle - currentRotation) < 0.01f)
                {
                    recoilState = RecoilState.None;
                    recoilTimer.Stop();
                }
                break;
        }
    }

    void HandleReload()
    {
        if (weaponManager.CurrentAmmo >= weaponManager.Weapon.MaxAmmo) return;
        if (isReload && !reloadTimer.IsRunning)
        {
            reloadTimer.Start();
            weaponManager.ReloadAmmo();
        }
    }

    //Set current tick samples
    void HandleMovement()
    {
        if (direction.sqrMagnitude > 0f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            rb.rotation = Quaternion.RotateTowards(rb.rotation, targetRotation, rotationSpeed * ServerTickTime);

            Vector3 velocity = movementDirection * movementSpeed * ServerTickTime;
            rb.velocity = new Vector3(velocity.x, velocity.y, velocity.z);
        }
        else
            rb.velocity = new Vector3 (0f, rb.velocity.y, 0f);
    }

    //Get current tick samples
    void HandleDirection()
    {
        //For First Person
        Quaternion angleAxis = Quaternion.AngleAxis(mainCam.eulerAngles.y, Vector3.up);
        movementDirection = angleAxis * new Vector3(InputReader.Singleton.MoveInput.x, 0f, InputReader.Singleton.MoveInput.y).normalized;
        direction = QuaternionPositionConverter.AngleToDirection(directionRotationY);
    }

    void HandleTimers()
    {
        fireTimer.Tick(Time.deltaTime);
        reloadTimer.Tick(Time.deltaTime);
        recoilTimer.Tick(Time.deltaTime);
    }

    void OnFire(bool isFire)
    {
        this.isFire = isFire;
    }

    void OnReload(bool isReload)
    {
        this.isReload = isReload;
    }

    #region Message
    void HandleServerState(ushort fromClientId, Vector3 position, Quaternion rotation, float cameraRotationX, Vector3 velocity, Vector3 angularVelocity, int tick)
    {
        LatestServerState.FromClientId = fromClientId;
        LatestServerState.position = position;
        LatestServerState.rotation = rotation;
        LatestServerState.cameraRotationX = cameraRotationX;
        LatestServerState.velocity = velocity;
        LatestServerState.angularVelocity = angularVelocity;
        LatestServerState.Tick = tick;
    }

    [MessageHandler((ushort)ServerToClientID.State)]
    private static void OnReceiveState(Message message)
    {
        ushort fromClientId = message.GetUShort();
        if (Player.playerList.TryGetValue(fromClientId, out Player player))
            player.NetworkPlayerController.HandleServerState(fromClientId, message.GetVector3(), message.GetQuaternion(), message.GetFloat(), message.GetVector3(), message.GetVector3(), message.GetInt());
    }
    #endregion

    enum PredictionError
    {
        None = 1,
        TinyError,
        MediumError,
        MajorError,
        Cheating,
    }

    enum RecoilState
    {
        None,
        Recoiling,
        Recovering,
    }
}
