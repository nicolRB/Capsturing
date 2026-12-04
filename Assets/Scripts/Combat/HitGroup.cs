using System.Collections.Generic;
using UnityEngine;

public class HitGroup
{
    // Se hitInterval <= 0: cada alvo só é atingido uma vez.
    // Se > 0: o alvo pode ser atingido de novo após esse intervalo.
    private readonly Dictionary<Component, float> lastHitTime = new Dictionary<Component, float>();
    private readonly float hitInterval;

    public HitGroup(float hitInterval = 0f) { this.hitInterval = hitInterval; }

    public bool TryRegisterHit(Component target)
    {
        float now = Time.time;
        if (lastHitTime.TryGetValue(target, out float last))
        {
            if (hitInterval <= 0f || now - last < hitInterval)
                return false;
        }
        lastHitTime[target] = now;
        return true;
    }
}