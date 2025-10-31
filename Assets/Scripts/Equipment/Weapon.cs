using UnityEngine;

[CreateAssetMenu(menuName = "Equipment/Weapon")]
public class Weapon : ScriptableObject
{
    [SerializeField] private int id;
    [HideInInspector] public int Id => id;
    [SerializeField] private string weaponName;
    [HideInInspector] public string WeaponName => weaponName;
    [SerializeField] private string aimSprite;
    [SerializeField] private int maxAmmo;
    [HideInInspector] public int MaxAmmo => maxAmmo;
    [SerializeField] private float fireRate;
    [HideInInspector] public float FireRate => fireRate;
    [SerializeField] private float reloadTime = 1;
    [HideInInspector] public float ReloadTime => reloadTime;
    [SerializeField] private float speed = 1;
    [HideInInspector] public float Speed => speed;
    [SerializeField] private float recoilX;
    [HideInInspector] public float RecoilX => recoilX;
    [SerializeField] private float recoilY;
    [HideInInspector] public float RecoilY => recoilY;
    [SerializeField] private float recoilTime;
    [HideInInspector] public float RecoilTime => recoilTime;
    [SerializeField] private float bulletLifeTime;
    [HideInInspector] public float BulletLifeTime => bulletLifeTime;
    [SerializeField] private GameObject weaponPrefab;
    [HideInInspector] public GameObject WeaponPrefab => weaponPrefab;
    [SerializeField] private GameObject bullet;
    [HideInInspector] public GameObject Bullet => bullet;

    void OnEnable()
    {
        #if UNITY_EDITOR
        string path = UnityEditor.AssetDatabase.GetAssetPath(GetInstanceID());
        weaponName = System.IO.Path.GetFileNameWithoutExtension(path);
        aimSprite = weaponName;
        if (weaponPrefab == null || bullet == null)
            Debug.LogWarning($"{WeaponName}'s Weapon or Bullet prefab is not set. This may cause weapon to not work properly");
        #endif
    }

    #if UNITY_EDITOR
    void OnValidate()
    {
        id = InitializeID();
        SetWeaponName();
        aimSprite = weaponName;
    }

    private int InitializeID()
    {
        int value = GetHashCode();
        if (value < 0) value *= -1;
        return value;
    }

    private void SetWeaponName()
    {
        string path = UnityEditor.AssetDatabase.GetAssetPath(GetInstanceID());
        weaponName = System.IO.Path.GetFileNameWithoutExtension(path);
    }
    #endif
}
