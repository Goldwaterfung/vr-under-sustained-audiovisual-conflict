using UnityEditor;

[CustomEditor(typeof(Weapon))]
public class WeaponEditor : Editor
{
    SerializedProperty id;
    SerializedProperty weaponName;
    SerializedProperty aimSprite;
    SerializedProperty maxAmmo;
    SerializedProperty fireRate;
    SerializedProperty reloadTime;
    SerializedProperty speed;
    SerializedProperty recoilX;
    SerializedProperty recoilY;
    SerializedProperty recoilTime;
    SerializedProperty bulletLifeTime;
    SerializedProperty weapon;
    SerializedProperty bullet;
    void OnEnable()
    {
        id = serializedObject.FindProperty("id");
        weaponName = serializedObject.FindProperty("weaponName");
        aimSprite = serializedObject.FindProperty("aimSprite");
        maxAmmo = serializedObject.FindProperty("maxAmmo");
        fireRate = serializedObject.FindProperty("fireRate");
        reloadTime = serializedObject.FindProperty("reloadTime");
        speed = serializedObject.FindProperty("speed");
        recoilX = serializedObject.FindProperty("recoilX");
        recoilY = serializedObject.FindProperty("recoilY");
        recoilTime = serializedObject.FindProperty("recoilTime");
        bulletLifeTime = serializedObject.FindProperty("bulletLifeTime");
        weapon = serializedObject.FindProperty("weaponPrefab");
        bullet = serializedObject.FindProperty("bullet");

        id.intValue = InitializeID();
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        serializedObject.Update();
        if (weapon.objectReferenceValue == null || bullet.objectReferenceValue == null)
            EditorGUILayout.HelpBox("Weapon or Bullet is not set", MessageType.Error);
        serializedObject.ApplyModifiedProperties();
    }

    private int InitializeID()
    {
        int value = GetHashCode();
        if (value < 0) value *= -1;
        return value;
    }
}
