using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Camera mainCamera;
    public Transform objectToFollow;
    public float distance = 5.0f;
    public bool constrainX = false;
    public bool constrainY = false;
    public bool constrainZ = false;
    public bool constrainRotationX = false;
    public bool constrainRotationY = false;
    public bool constrainRotationZ = false;

    void Update()
    {
        // Check if the camera and object are assigned
        if (mainCamera != null && objectToFollow != null)
        {
            // Calculate the target position based on camera's forward direction and distance
            Vector3 targetPosition = mainCamera.transform.position + mainCamera.transform.forward * distance;

            // Apply position constraints if enabled
            if (constrainX) targetPosition.x = objectToFollow.position.x;
            if (constrainY) targetPosition.y = objectToFollow.position.y;
            if (constrainZ) targetPosition.z = objectToFollow.position.z;

            // Set the object's position
            objectToFollow.position = targetPosition;

            // Rotate the object to face the camera
            Quaternion targetRotation = Quaternion.LookRotation(mainCamera.transform.forward, mainCamera.transform.up);

            // Apply rotation constraints if enabled
            if (constrainRotationX) targetRotation.eulerAngles = new Vector3(objectToFollow.rotation.eulerAngles.x, targetRotation.eulerAngles.y, targetRotation.eulerAngles.z);
            if (constrainRotationY) targetRotation.eulerAngles = new Vector3(targetRotation.eulerAngles.x, objectToFollow.rotation.eulerAngles.y, targetRotation.eulerAngles.z);
            if (constrainRotationZ) targetRotation.eulerAngles = new Vector3(targetRotation.eulerAngles.x, targetRotation.eulerAngles.y, objectToFollow.rotation.eulerAngles.z);

            objectToFollow.rotation = targetRotation;
        }
        else
        {
            Debug.LogError("Camera or Object not assigned to FollowCamera script.");
        }
    }
}
