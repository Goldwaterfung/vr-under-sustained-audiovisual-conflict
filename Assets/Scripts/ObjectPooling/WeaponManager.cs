using System;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.Pool;

/// <summary>
/// Object Pooling with Stack Method
/// </summary>
public class WeaponManager : MonoBehaviour
{
    [SerializeField] private Weapon weapon;
    public Weapon Weapon => weapon;
    public GameObject WeaponInstance { get; private set; }
    public int CurrentAmmo { get; private set; }
    private int capacity => Weapon.MaxAmmo + 10;

    Vector3 weaponRotation;
    Vector3 rotationVelocity;
    float recoilVelocity;
    float targetRecoilVelocity;
    Vector3 targetWeaponRotation;
    Vector3 targetRotationVelocity;

    [SerializeField] private TwoBoneIKConstraint rightHandIK;
    [SerializeField] private TwoBoneIKConstraint leftHandIK;
    [SerializeField] private Transform rightHandTarget;
    private Transform rightHandReferenceTarget;
    [SerializeField] private Transform leftHandTarget;
    private Transform leftHandReferenceTarget;

    private ObjectPool<Bullet> pool;
    public ObjectPool<Bullet> Pool
    {
        get
        {
            if (pool == null)
            {
                if (Weapon == null) throw new Exception("Weapon is null. Please check bullet script is attached to bullet prefab");
                pool = new ObjectPool<Bullet>(CreatePooledItem, 
                                                                        OnTakeFromPool, 
                                                                        OnReturnedToPool, 
                                                                        OnDestroyPoolObject, 
                                                                        true, 
                                                                        capacity, 
                                                                        capacity * 200);
            }
            return pool;
        }
    }

    void Awake()
    {
        Transform spawnPoint = transform.Find("WeaponSpawnPoint");
        if (spawnPoint == null) throw new Exception("WeaponSpawnPoint is not found, setup an empty game object named WeaponSpawnPoint in prefab first.");
        WeaponInstance = Instantiate(Weapon.WeaponPrefab, spawnPoint.position, spawnPoint.rotation);
        CurrentAmmo = weapon.MaxAmmo;

        if (rightHandIK == null || leftHandIK == null) throw new Exception ("Please assign RightHandIK and leftHandIK to the script first.");
        if (rightHandTarget == null || leftHandTarget == null)  throw new Exception ("Please assign RightHandTarget and leftHandTarget to the script first.");
    }

    void OnEnable()
    {
        rightHandReferenceTarget = WeaponInstance.transform.Find("RightHandConstraint");
        leftHandReferenceTarget = WeaponInstance.transform.Find("LeftHandConstraint");

        if (rightHandReferenceTarget == null || leftHandReferenceTarget == null) throw new Exception ("Attach (RightHandConstraint) and (LeftHandConstraint) as Weapon child first.");

        rightHandIK.data.target = rightHandTarget;
        leftHandIK.data.target = leftHandTarget;
    }

    void Start()
    {
        pool = new ObjectPool<Bullet>(CreatePooledItem, 
                                                                OnTakeFromPool, 
                                                                OnReturnedToPool, 
                                                                OnDestroyPoolObject, 
                                                                true, 
                                                                capacity, 
                                                                capacity * 200);

        weaponRotation = WeaponInstance.transform.localRotation.eulerAngles;
    }

    void Update()
    {
        UpdateHandTarget();
    }

    public void SwayWeapon(Vector2 inputValue)
    {
        targetWeaponRotation.y += inputValue.x * Time.deltaTime;
        targetWeaponRotation.x += -inputValue.y * Time.deltaTime;
        targetWeaponRotation.x = Mathf.Clamp(targetWeaponRotation.x, -3f, 3f);
        targetWeaponRotation.y = Mathf.Clamp(targetWeaponRotation.y, -3f, 3f);
        targetWeaponRotation = Vector3.SmoothDamp(targetWeaponRotation, Vector3.zero, ref targetRotationVelocity, 0.1f);
        weaponRotation = Vector3.SmoothDamp(weaponRotation, targetWeaponRotation, ref rotationVelocity, 0.1f);
        WeaponInstance.transform.localRotation = Quaternion.Euler(weaponRotation);
    }

    private void UpdateHandTarget()
    {
        rightHandTarget.SetPositionAndRotation(rightHandReferenceTarget.position, rightHandReferenceTarget.rotation);
        leftHandTarget.SetPositionAndRotation(leftHandReferenceTarget.position, leftHandReferenceTarget.rotation);
    }

    private Bullet CreatePooledItem()
    {
        GameObject go = Instantiate(Weapon.Bullet);
        Bullet bullet = go.GetComponent<Bullet>();
        if (bullet == null) throw new Exception("Bullet is null");
        bullet.SetPool(Pool, Weapon.BulletLifeTime);
        return bullet;
    }

    internal void UpdateCurrentAmmo()
    {
        CurrentAmmo--;
    }

    internal void ReloadAmmo()
    {
        CurrentAmmo = weapon.MaxAmmo;
    }

    public float CalculateRecoilWithOriginalAngle(ref float targetRecoilY, float recoilY)
    {
        targetRecoilY = targetWeaponRotation.x - recoilY;
        return targetWeaponRotation.x;
    }

    public void HandleRecoil(float targetRecoilY, float time)
    {
        targetWeaponRotation.x = Mathf.SmoothDamp(targetWeaponRotation.x, -Mathf.Abs(targetRecoilY), ref targetRecoilVelocity, time);
        weaponRotation.x = Mathf.SmoothDamp(weaponRotation.x, targetWeaponRotation.x, ref recoilVelocity, time);
        WeaponInstance.transform.localRotation = Quaternion.Euler(weaponRotation);
    }

    //Called when a bullet is taken from the pool
    private void OnTakeFromPool(Bullet bullet)
    {
        //Activate
        bullet.gameObject.SetActive(true);
    }

    //Called when a bullet is destroyed (e.g., when the pool is cleared, or the pool reached max size)
    private void OnDestroyPoolObject(Bullet bullet)
    {
        Destroy(bullet.gameObject);
    }

    //Called when a bullet is returned to the pool
    private void OnReturnedToPool(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
    }
}
