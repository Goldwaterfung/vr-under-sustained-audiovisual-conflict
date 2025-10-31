using UnityEngine;

public class CameraManager : MonoBehaviour
{
    //private static CameraManager singleton;
    //internal static CameraManager Singleton
    //{
    //    get => singleton;
    //    private set
    //    {
    //        if (singleton == null) singleton = value;
    //        else if (singleton != value)
    //        {
    //            Debug.Log($"{nameof(CameraManager)} instance already existed, destroying duplicate.");
    //            Destroy(value);
    //        }
    //    }
    //}

    public float cameraRotationX { get; private set; }

    //void Awake()
    //{
    //    singleton = this;
    //}

    void Start()
    {
        cameraRotationX = transform.localRotation.eulerAngles.x;
    }

    public void SetCamPosition(Transform targetTransform, Transform cameraTransform = null, float XOffset = 0.085f, float YOffest = 1.5f, float ZOffset = 0f)
    {
        transform.position = new Vector3(targetTransform.position.x + XOffset, targetTransform.position.y + YOffest, targetTransform.position.z + ZOffset);
        if (cameraTransform != null) cameraTransform.position = transform.position;
    }

    public float CalculateRecoilWithOriginalAngle(ref float targetRecoilY, float recoilY)
    {
        targetRecoilY = cameraRotationX - recoilY;
        return cameraRotationX;
    }

    public void SetCameraRotation(Vector2 lookInput, float clampValue)
    {
        cameraRotationX += -lookInput.y * Time.deltaTime;
        cameraRotationX = Mathf.Clamp(cameraRotationX, -clampValue, clampValue);

        transform.localRotation = Quaternion.Euler(cameraRotationX, 0, 0);
    }

    public void SetCameraRotation(float cameraRotationX)
    {
        this.cameraRotationX = cameraRotationX;
        transform.localRotation = Quaternion.Euler(cameraRotationX, 0, 0);
    }

    public float RecoilCamera(float targetRecoilY, float recoilYVelocity, float time)
    {
        cameraRotationX = Mathf.SmoothDamp(cameraRotationX, targetRecoilY, ref recoilYVelocity, time);
        transform.localRotation = Quaternion.Euler(cameraRotationX, 0, 0);
        
        return cameraRotationX;
    }
}
