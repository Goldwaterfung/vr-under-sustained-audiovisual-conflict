using UnityEngine;

public class RandomOffset : MonoBehaviour
{
    Transform parent;
    [SerializeField] float offsetY = 0.5f;
    [SerializeField] float offsetZ = 0.5f;
    float directionAngle;
    Vector3 localOffset;
    Vector3 targetPosition;
    Vector3 velocity = Vector3.zero;
    Timer updateTimer;

    void Start()
    {
        parent = transform.parent;
        updateTimer = new Timer(3f);
        UpdateOffset();
    }

    // Update is called once per frame
    void Update()
    {
        if (updateTimer.Tick())
        {
            UpdateOffset();
        }

        // Transform offset relative to parent's direction
        //localOffset = parent.up * offsetY + parent.forward * offsetZ;
        // Update target position every frame to track parent's movement
        targetPosition = parent.position + localOffset;

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, 1f);
    }

    void UpdateOffset()
    {
        offsetY = Random.Range(0f, 1.5f);
        offsetZ = Random.Range(-1f, 1f);
    }
}

