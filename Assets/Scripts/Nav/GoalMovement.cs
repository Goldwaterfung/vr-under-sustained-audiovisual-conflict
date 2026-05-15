using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class GoalMovement : MonoBehaviour
{
    private Transform goal;
    [SerializeField] private SplineContainer splineContainer;
    [SerializeField, Range(5f, 7f)] private float interval = 5f; // seconds between moves
    [SerializeField] private bool randomize = true; // choose random t each time or step along
    [SerializeField, Range(0.01f, 1f)] private float step = 0.1f; // used when not random
    [SerializeField] private bool alignRotation = true; // align goal rotation to spline tangent

    private float t = 0f;
    private Coroutine moveCoroutine;

    void OnEnable()
    {
        goal = this.transform;
        // start periodic updates
        moveCoroutine = StartCoroutine(UpdatePositionRoutine());
        
        if (splineContainer != null)
        {
            UpdateGoalOnSpline(goal);
        }
    }

    // Start is removed as logic is moved to OnEnable for object pooling support

    IEnumerator UpdatePositionRoutine()
    {
        while (true)
        {
            interval = Random.Range(5f, 7f);
            yield return new WaitForSeconds(interval);
            if (this.goal == null || splineContainer == null)
                continue;

            if (randomize)
            {
                t = Random.value; // 0..1
            }
            else
            {
                t += step;
                if (t > 1f) t -= 1f;
            }

            UpdateGoalOnSpline(goal);
        }
    }

    public void SetSplineContainer(SplineContainer container)
    {
        splineContainer = container;
        if (goal != null && splineContainer != null)
        {
            UpdateGoalOnSpline(goal);
        }
    }

    private void UpdateGoalOnSpline(Transform goal)
    {
        // Use SplineContainer.Evaluate so container transform / scaling is applied,
        // and retrieve tangent/up to orient the goal along the spline.
        if (splineContainer.Evaluate(t, out var pos, out var tangent, out var up))
        {
            goal.position = new Vector3(pos.x, pos.y, pos.z);

            if (alignRotation)
            {
                var tan = new Vector3(tangent.x, tangent.y, tangent.z);
                var upV = new Vector3(up.x, up.y, up.z);
                if (tan.sqrMagnitude > 0.0001f)
                    goal.rotation = Quaternion.LookRotation(tan.normalized, upV.normalized);
            }
        }
    }

    void OnDisable()
    {
        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);
    }
}