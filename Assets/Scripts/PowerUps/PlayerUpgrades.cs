using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerUpgrades : MonoBehaviour
{
    [Header("Hook existing components")]
    public ShockwavePropulsion shockwave;
    public WasdMover wasdMover;

    [Header("Grounded drag used by sticky boots, ect")]
    public float baseGroundDrag = 0f;
    public float extraGroundDrag = 0f;

    readonly Dictionary<string, int> _stacks = new();

    public bool ApplyPowerUp(PowerUpDefinition def)
    {
        if (!def) return false;

        _stacks.TryGetValue(def.id, out int current);
        if (!def.stackable && current >= 1) return false;
        if (def.stackable && current >= def.maxStacks) return false;

        _stacks[def.id] = current + 1;

        // Apply Mobility
        if (def.grantWASD && wasdMover)
            wasdMover.enabled = true;

        if(wasdMover)
        {
            wasdMover.accel += def.addAccel;
            wasdMover.maxSpeed += def.addMaxSpeed;
            if(def.airControlFactor >= 0f)
                wasdMover.airControlFactor = def.airControlFactor;
        }

        // Apply Shockwave
        if(shockwave)
        {
            shockwave.cooldown *= Mathf.Max(0.01f, def.cooldownMultiplier);
            shockwave.maxRadius *= def.radiusMultiplier;
            shockwave.peakForce *= def.forceMultiplier;
        }

        // Apply Utility
        if(def.stickyBoots)
            extraGroundDrag += def.groundedDragAdd;

        return true;
    }

    public float GetCurrentGroundDrag() => baseGroundDrag + extraGroundDrag;
}
