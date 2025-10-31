using UnityEngine;

public class StatePayload : Payload
{
    public Vector3 position;
    public Quaternion rotation;
    public float cameraRotationX;
    public Vector3 velocity;
    public Vector3 angularVelocity;
}