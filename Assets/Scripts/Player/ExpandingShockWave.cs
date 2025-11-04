using UnityEngine;
using System.Collections.Generic;

public class ExpandingShockwave : MonoBehaviour
{
    [Header("Physics")]
    [Min(0.1f)] public float maxRadius = 8f;         
    [Min(0.1f)] public float expansionSpeed = 40f;   
    [Min(0.1f)] public float peakForce = 30f;        
    public float upwardModifier = 0f;                
    public LayerMask affectedLayers = ~0;            
    public bool destroyAtMax = true;                 
    public float lifetimeAfterMax = 0.05f;           

    [Header("VFX (optional)")]
    public Transform ring;                           

    // internal state
    float _radius;
    Vector3 _origin;
    static readonly Collider[] _hits = new Collider[96];
    readonly HashSet<int> _alreadyAffected = new HashSet<int>();

    void Awake()
    {
        _origin = transform.position;
        _radius = 0f;
        if (ring) ring.localScale = Vector3.zero;
    }

    void FixedUpdate()
    {
        _radius = Mathf.Min(maxRadius, _radius + expansionSpeed * Time.fixedDeltaTime);
        if (ring) ring.localScale = Vector3.one * (_radius * 2f);

        
        int count = Physics.OverlapSphereNonAlloc(
            _origin, _radius, _hits, affectedLayers, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            var rb = _hits[i].attachedRigidbody;
            if (!rb) continue;

            int id = rb.GetInstanceID();
            if (_alreadyAffected.Contains(id)) continue;
            _alreadyAffected.Add(id);

            rb.AddExplosionForce(peakForce, _origin, maxRadius, upwardModifier, ForceMode.Impulse);
        }

        // 4) Cleanup when done
        if (destroyAtMax && _radius >= maxRadius)
            Destroy(gameObject, lifetimeAfterMax);
    }

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(Application.isPlaying ? _origin : transform.position, _radius);
    }
#endif
}
