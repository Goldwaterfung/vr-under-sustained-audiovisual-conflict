using System;
using UnityEngine;
using UnityEngine.InputSystem;

#if UNITY_ANDROID || UNITY_IOS
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
#endif

public class InputReader : MonoBehaviour
{
    private static InputReader singleton;
    internal static InputReader Singleton
    {
        get => singleton;
        private set
        {
            if (singleton == null) singleton = value;
            else if (singleton != value)
            {
                Debug.Log($"{nameof(InputReader)} instance already existed, destroying duplicate.");
                Destroy(value);
            }
        }
    }
    internal Vector2 MoveInput { get; private set; }
    internal Vector2 LookInput { get; private set; }
    private int moveTouchId = -1;
    private int lookTouchId = -1;
    internal event Action<bool> FireInput = delegate { };
    internal event Action<bool> ReloadInput = delegate { };

    private PlayerInputActions inputActions;

   void Awake()
   {
        Singleton = this;
        
        #if UNITY_ANDROID || UNITY_IOS
        EnhancedTouchSupport.Enable();
        #endif
   }
   
    void OnEnable()
    {
        if (inputActions == null)
        {
            inputActions = new PlayerInputActions();
            inputActions.Player.Fire.performed += OnFire;
            inputActions.Player.Fire.canceled += OnFire;
            inputActions.Player.Reload.performed += OnReload;
            inputActions.Player.Reload.canceled += OnReload;
            
            #if UNITY_STANDALONE
            inputActions.Player.Move.started += OnMove;
            inputActions.Player.Move.performed += OnMove;
            inputActions.Player.Move.canceled += OnMove;
            inputActions.Player.Look.started += OnLook;
            inputActions.Player.Look.performed += OnLook;
            inputActions.Player.Look.canceled += OnLook;
            #endif 
        }
        inputActions.Player.Enable();

        #if UNITY_ANDROID || UNITY_IOS
        Touch.onFingerDown += HandleFingerDown;
        Touch.onFingerMove += HandleFingerMove;
        Touch.onFingerUp += HandleFingerUp;
        #endif
    }

    void OnDisable()
    {
        if (inputActions == null)
            return;
        
        inputActions.Player.Fire.performed -= OnFire;
        inputActions.Player.Fire.canceled -= OnFire;
        inputActions.Player.Reload.performed -= OnReload;
        inputActions.Player.Reload.canceled -= OnReload;

        #if UNITY_STANDALONE
        inputActions.Player.Move.started -= OnMove;
        inputActions.Player.Move.performed -= OnMove;
        inputActions.Player.Move.canceled -= OnMove;
        inputActions.Player.Look.started -= OnLook;
        inputActions.Player.Look.performed -= OnLook;
        inputActions.Player.Look.canceled -= OnLook;
        #endif
        
        inputActions.Player.Disable();

        #if UNITY_ANDROID || UNITY_IOS
        Touch.onFingerDown -= HandleFingerDown;
        Touch.onFingerMove -= HandleFingerMove;
        Touch.onFingerUp -= HandleFingerUp;

        EnhancedTouchSupport.Disable();
        #endif
    }

    void OnDestroy()
    {
        singleton = null;
    }

    #if UNITY_ANDROID || UNITY_IOS
    void Update()
    {
        foreach (var touch in Touch.activeTouches)
        {
            if (!touch.isInProgress) continue;

            if (touch.phase == TouchPhase.Stationary)
                if (touch.touchId == moveTouchId)
                    MoveInput = Gamepad.current.leftStick.ReadValue();
                if (touch.touchId == lookTouchId)
                    LookInput = touch.delta * 10;
        }
    }

    void HandleFingerDown(Finger finger)
    {
        if (finger.screenPosition.x < Screen.width * 0.3)
            moveTouchId = finger.currentTouch.touchId;
        if (finger.screenPosition.x > Screen.width * 0.3)
            lookTouchId = finger.currentTouch.touchId;
    }

    void HandleFingerMove(Finger finger)
    {
        if (finger.currentTouch.touchId == moveTouchId)
            MoveInput = Gamepad.current.leftStick.ReadValue();
        if (finger.currentTouch.touchId == lookTouchId)
            LookInput = finger.currentTouch.delta * 10;
    }

    void HandleFingerUp(Finger finger)
    {
        ResetInput(finger.currentTouch.touchId);
    }

    void ResetInput(int touchId)
    {
        if (touchId == moveTouchId)
        {
            moveTouchId = -1;
            MoveInput = Vector2.zero;
        }
        if (touchId == lookTouchId)
        {
            lookTouchId = -1;
            LookInput = Vector2.zero;
        }
    }
    #endif

    #if UNITY_STANDALONE
    public void OnMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        LookInput = context.ReadValue<Vector2>();
    }
    #endif

    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.performed) FireInput.Invoke(true);
        if (context.canceled) FireInput.Invoke(false);
    }

    public void OnReload(InputAction.CallbackContext context)
    {
        if (context.performed) ReloadInput.Invoke(true);
        if (context.canceled) ReloadInput.Invoke(false);
    }
}
