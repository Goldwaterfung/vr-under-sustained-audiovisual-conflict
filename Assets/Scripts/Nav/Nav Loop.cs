using UnityEngine;
using UnityEngine.AI;

using TrustYourEars.Game;

/// <summary>
/// Use physics raycast hit from mouse click to set agent destination 
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
    public class NavLoop : MonoBehaviour
{
    [Header("Animal type")]
    public Animal animalType;

    [Header("Navigation")]
    public Transform goal;
    private NavMeshAgent m_Agent;

    [Header("Animation")]
    public float walkThreshold = 0.1f;
    public float runThreshold = 2.0f;
    private Animator animator;
    private bool isWalking = false;
    private bool isRunning = false;

    [Header("WWise")]
    [SerializeField] private GameObject soundObject;
    [SerializeField] private AK.Wwise.Event soundEvent;
    [SerializeField] private AK.Wwise.Event footstepEvent;
    public float walkInterval = 0.5f;
    public float runInterval = 0.3f;
    private float lastFootstepTime = 0f;
    private float nextSoundTime = 0f;
    private bool isWaitingForSound = false;

    [Header("MeshRenderer for Experimental Condition")]
    [SerializeField] private SkinnedMeshRenderer meshRenderer;

    // Incongruent Condition State
    private bool isIncongruent = false;
    private float incongruentAngle = 0f;
    private Transform playerCamera;

    public Transform SoundEmitterTransform => soundObject != null ? soundObject.transform : null;

    void OnEnable()
    {
        if (LevelManager.Instance != null)
        {
            HandleConditionalMeshRenderer(LevelManager.Instance.GetCurrentLevelData().experimentalCondition);
        }
    }
    
    void Start()
    {
        m_Agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        if (animator != null)
        {
            isWalking = animator.GetBool("Walk");
            isRunning = animator.GetBool("Run");
        }

        if (Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }
        
        ApplyExperimentalCondition();
        ScheduleNextSound();
    }

    private void ApplyExperimentalCondition()
    {
        if (LevelManager.Instance == null) return;
        
        var condition = LevelManager.Instance.GetCurrentLevelData().experimentalCondition;

        switch (condition)
        {
            case ExperimentalCondition.Congruent:
                // Sound comes from the visual object (local position 0)
                isIncongruent = false;
                if (soundObject != null) soundObject.transform.localPosition = Vector3.zero;
                break;
                
            case ExperimentalCondition.Incongruent:
                isIncongruent = true;
                // Random angle between 60 and 65 degrees (left or right)
                float directionSign = Random.value > 0.5f ? 1f : -1f;
                incongruentAngle = Random.Range(60f, 65f) * directionSign;
                Debug.Log($"Incongruent Condition: Offset Angle {incongruentAngle}");
                break;
                
            case ExperimentalCondition.AudioOnly:
                // Visuals should be hidden, sound plays normally from the agent position
                // Visual hiding is handled by TargetSpawner or another component
                isIncongruent = false;
                if (soundObject != null) soundObject.transform.localPosition = Vector3.zero;
                break;
        }
    }

    private void UpdateIncongruentSoundPosition()
    {
        if (soundObject == null) return;
        
        if (playerCamera == null)
        {
            if (Camera.main != null) playerCamera = Camera.main.transform;
            else return;
        }

        // Calculate vector from player to visual agent
        Vector3 playerToAgent = transform.position - playerCamera.position;

        // Rotate around Y axis by the determined angle
        // This ensures the sound comes from a direction offset by 'incongruentAngle' relative to the player's view of the agent
        Quaternion rotation = Quaternion.Euler(0, incongruentAngle, 0);
        Vector3 playerToSound = rotation * playerToAgent;

        // Update sound object world position
        soundObject.transform.position = playerCamera.position + playerToSound;
    }

    void Update()
    {
        if (goal != null && m_Agent != null)
        {
            m_Agent.destination = goal.position;

            if (animator != null) ScheduleFootstepSound();

            if (isWaitingForSound && Time.time >= nextSoundTime) PlaySoundEvent();
        }

        if (isIncongruent)
        {
            UpdateIncongruentSoundPosition();
        }
    }

    private void ScheduleNextSound()
    {
        float delay = Random.Range(1.0f, 1.5f);
        nextSoundTime = Time.time + delay;
        isWaitingForSound = true;
    }

    private void PlaySoundEvent()
    {
        isWaitingForSound = false;
        if (soundEvent != null && soundObject != null)
        {
            soundEvent.Post(soundObject, (uint)AkCallbackType.AK_EndOfEvent, OnSoundEndCallback);
        }
    }

    private void OnSoundEndCallback(object in_cookie, AkCallbackType in_type, object in_info)
    {
        if (in_type == AkCallbackType.AK_EndOfEvent)
        {
            ScheduleNextSound();
        }
    }

    private void ScheduleFootstepSound()
    {
        if (footstepEvent != null && soundObject != null)
        {
            float speed = m_Agent.velocity.magnitude;

            bool shouldWalk = speed > walkThreshold;
            bool shouldRun = speed > runThreshold;
            if (shouldRun) shouldWalk = false; // Running takes precedence

            if (isWalking != shouldWalk)
            {
                isWalking = shouldWalk;
                animator.SetBool("Walk", isWalking);
            }

            if (isRunning != shouldRun)
            {
                isRunning = shouldRun;
                animator.SetBool("Run", isRunning);
            }

            bool isMoving = shouldWalk || shouldRun;
            float currentInterval = shouldRun ? runInterval : walkInterval;

            if (isMoving && Time.time - lastFootstepTime >= currentInterval)
            {
                footstepEvent.Post(soundObject);
                lastFootstepTime = Time.time;
            }
        }
    }

    private void HandleConditionalMeshRenderer(ExperimentalCondition condition)
    {
        if (meshRenderer == null) return;

        switch (condition)
        {
            case ExperimentalCondition.Congruent:
                meshRenderer.enabled = true;
                break;
            case ExperimentalCondition.Incongruent:
                meshRenderer.enabled = true;
                break;
            case ExperimentalCondition.AudioOnly:
                meshRenderer.enabled = false;
                break;
        }
    }
}
