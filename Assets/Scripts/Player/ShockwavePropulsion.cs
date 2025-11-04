using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class ShockwavePropulsion : MonoBehaviour
{
    [Header("References")]
    public Transform aimOrigin;                       
    public ExpandingShockwave shockwavePrefab;        

    [Header("Aiming")]
    public float maxAimDistance = 80f;                

    [Header("Wave Settings (sent to prefab)")]
    public LayerMask shockAffects;                    
    public float maxRadius = 8f;
    public float expansionSpeed = 40f;
    public float peakForce = 30f;
    public float upwardModifier = 0f;

    [Header("Input")]
    public string blastActionName = "Blast";
    public float cooldown = 0.35f;

    InputAction _blast;
    float _nextBlastTime;
    bool _blastQueued;

    void Awake()
    {
        var pi = GetComponent<PlayerInput>();
        _blast = pi.actions[blastActionName];
        _blast.performed += OnBlast;
    }

    void OnDestroy()
    {
        if (_blast != null) _blast.performed -= OnBlast;
    }

    void OnBlast(InputAction.CallbackContext ctx)
    {
        if (Time.time >= _nextBlastTime) _blastQueued = true;
    }

    void FixedUpdate()
    {
        if (!_blastQueued) return;

        if (!shockwavePrefab)
        {
            Debug.LogError("ShockwavePropulsion: No shockwavePrefab assigned.");
            _blastQueued = false;
            return;
        }
        if (!aimOrigin && !Camera.main)
        {
            Debug.LogError("ShockwavePropulsion: Aim origin not set and no Camera.main found.");
            _blastQueued = false;
            return;
        }

        _blastQueued = false;
        _nextBlastTime = Time.time + cooldown;

        Vector3 spawnPos = GetAimPoint();
        var wave = Instantiate(shockwavePrefab, spawnPos, Quaternion.identity);
        wave.maxRadius = maxRadius;
        wave.expansionSpeed = expansionSpeed;
        wave.peakForce = peakForce;
        wave.upwardModifier = upwardModifier;
        wave.affectedLayers = shockAffects;
    }

    Vector3 GetAimPoint()
    {
        Transform cam = aimOrigin ? aimOrigin : Camera.main.transform;
        Ray ray = new Ray(cam.position, cam.forward);

        if (Physics.Raycast(ray, out var hit, maxAimDistance, ~0, QueryTriggerInteraction.Ignore))
            return hit.point;

        return cam.position + cam.forward * Mathf.Min(maxAimDistance, 12f);
    }
}
