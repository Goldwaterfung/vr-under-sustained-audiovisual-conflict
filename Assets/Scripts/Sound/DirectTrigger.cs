using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class DirectTrigger : MonoBehaviour
{
    [Header("WWise")]
    [SerializeField] private GameObject soundObject;
    [SerializeField] private List<AK.Wwise.Event> soundEvents;
    [Header("Behavior")]
    [SerializeField] private float minDelay = 1.0f;
    [SerializeField] private float maxDelay = 1.5f;
    [Header("Spline to follow")]
    [SerializeField] private List<SplineContainer> splineContainers;

    // Active spline and index (selected by buttons)
    private SplineContainer activeSpline = null;
    private int activeSplineIndex = -1;

    private float nextSoundTime = 0f;
    private bool isWaitingForSound = false;
    // Index of the currently selected event from soundEvents. -1 = none.
    private int selectedEventIndex = -1;


    [Header("Spline Follow")]
    [SerializeField] private float splineSpeed = 0.2f; // normalized units per second (0..1)
    [SerializeField] private bool followOnStart = true;
    [SerializeField] private bool loopSpline = true;
    [SerializeField] private bool alignRotation = true;

    private float splineT = 0f; // normalized position along spline (0..1)
    private bool isFollowing = false;
    // Play the currently selected event from the soundEvents list (if any).
    public void PlaySound()
    {
        if (soundObject == null) return;
        if (selectedEventIndex >= 0 && soundEvents != null && selectedEventIndex < soundEvents.Count)
        {
            var evt = soundEvents[selectedEventIndex];
            if (evt != null) evt.Post(soundObject);
        }
    }

    // Public trigger methods for individual sounds in the soundEvents list.
    public void TriggerTiger()  { PostSoundByIndex(0); }
    public void TriggerDog()    { PostSoundByIndex(1); }
    public void TriggerCat()    { PostSoundByIndex(2); }
    public void TriggerDeer()   { PostSoundByIndex(3); }

    // Helper that safely posts the event at the given index from soundEvents.
    private void PostSoundByIndex(int index)
    {
        if (soundObject == null) return;
        if (soundEvents == null || index < 0 || index >= soundEvents.Count) return;
        var evt = soundEvents[index];
        if (evt == null) return;
        // remember selected index so PlaySound/PlayScheduledSound use it
        selectedEventIndex = index;
        evt.Post(soundObject);
    }

    void Update()
    {
        // Spline follow update (tick before sound scheduling)
        if (isFollowing && activeSpline != null)
        {
            splineT += splineSpeed * Time.deltaTime;
            if (splineT > 1f)
            {
                if (loopSpline) splineT -= 1f;
                else { splineT = 1f; isFollowing = false; }
            }

            if (activeSpline.Evaluate(splineT, out var pos, out var tangent, out var up))
            {
                transform.position = new Vector3(pos.x, pos.y, pos.z);
                if (alignRotation)
                {
                    var tan = new Vector3(tangent.x, tangent.y, tangent.z);
                    var upV = new Vector3(up.x, up.y, up.z);
                    if (tan.sqrMagnitude > 0.0001f)
                        transform.rotation = Quaternion.LookRotation(tan.normalized, upV.normalized);
                }
            }
        }

        if (isWaitingForSound && Time.time >= nextSoundTime)
        {
            PlayScheduledSound();
        }
    }


    void Start()
    {
        if (followOnStart && splineContainers != null && splineContainers.Count > 0)
        {
            SetActiveSpline(0);
            isFollowing = true;
        }
    }

    // Start following the currently active spline (or first if none selected)
    public void StartFollowing()
    {
        if (activeSpline == null)
        {
            if (splineContainers != null && splineContainers.Count > 0)
                SetActiveSpline(0);
            else
                return;
        }

        isFollowing = true;
        splineT = 0f;
    }

    // Start following a specific spline by index (callable from UI button)
    public void StartFollowingSpline(int index)
    {
        SetActiveSpline(index);
        StartFollowing();
    }

    public void StopFollowing()
    {
        isFollowing = false;
    }

    // Select which spline to follow from the `splineContainers` list.
    public void SetActiveSpline(int index)
    {
        if (splineContainers == null || index < 0 || index >= splineContainers.Count) return;
        activeSplineIndex = index;
        activeSpline = splineContainers[index];
        splineT = 0f;
    }

    private void ScheduleNextSound()
    {
        float delay = Random.Range(minDelay, maxDelay);
        nextSoundTime = Time.time + delay;
        isWaitingForSound = true;
    }

    private void PlayScheduledSound()
    {
        isWaitingForSound = false;
        if (soundObject == null) return;

        if (selectedEventIndex >= 0 && soundEvents != null && selectedEventIndex < soundEvents.Count)
        {
            var evt = soundEvents[selectedEventIndex];
            if (evt != null)
            {
                evt.Post(soundObject, (uint)AkCallbackType.AK_EndOfEvent, OnSoundEndCallback);
            }
        }
    }

    private void OnSoundEndCallback(object in_cookie, AkCallbackType in_type, object in_info)
    {
        if (in_type == AkCallbackType.AK_EndOfEvent)
        {
            ScheduleNextSound();
        }
    }
}
