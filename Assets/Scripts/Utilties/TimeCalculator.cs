using UnityEngine;

public class Timer
{
    private float duration;
    private float elapsed;

    public Timer(float duration)
    {
        this.duration = duration;
        this.elapsed = 0f;
    }

    public bool Tick()
    {
        elapsed += Time.deltaTime;
        if (elapsed >= duration)
        {
            elapsed = 0f;
            return true;
        }
        return false;
    }
}