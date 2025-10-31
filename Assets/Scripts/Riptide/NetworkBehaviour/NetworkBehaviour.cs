using System;
using UnityEngine;

public abstract class NetworkBehaviour : MonoBehaviour
{
    protected float serverTimer;
    protected int currentTick;
    protected float ServerTickTime { get; private set; }

    protected event Action UpdateTick = delegate { };
    public Action BeforeNetworkTick = delegate { };
    public Action FinishNetworkUpdate = delegate { };

    protected void SetNewServerTick(float serverTickRate)
    {
        ServerTickTime = 1 / serverTickRate;
    }

    protected void SetServerTickAsDefault()
    {
        ServerTickTime = Time.fixedDeltaTime;
    }

    void Update()
    {
        if (ServerTickTime == default) throw new Exception("ServerTickTime is not set. Please set (ServerTickTime) before Update State.");

        if (BeforeNetworkTick != null) BeforeNetworkTick();

        serverTimer += Time.deltaTime;

        while (serverTimer >= ServerTickTime)
        {
            serverTimer -= ServerTickTime;
            UpdateTick.Invoke();
            NetworkUpdate();
            if (FinishNetworkUpdate != null) FinishNetworkUpdate();
            ++currentTick;
        }

        OnFinishNetworkTick();
    }

    protected virtual void NetworkUpdate() { }

    protected virtual void OnFinishNetworkTick() { }
}
