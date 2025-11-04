using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
public class WasdMover : MonoBehaviour
{
    public float accel = 25f;
    public float maxSpeed = 7.5f;
    public float airControlFactor = 0.5f;

    Rigidbody _rb;
    InputAction _move;
    bool _grounded;
    PlayerUpgrades _up;


    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _move = GetComponent<PlayerInput>().actions["Move"]; 
        _up = GetComponent<PlayerUpgrades>();
    }

    void FixedUpdate()
    {
        Vector2 raw = _move != null ? _move.ReadValue<Vector2>() : Vector2.zero;
        Vector3 wish = (transform.right * raw.x + transform.forward * raw.y);
        wish.y = 0f;

        float factor = _grounded ? 1f : airControlFactor;
        _rb.AddForce(wish.normalized * accel * factor, ForceMode.Acceleration);

        Vector3 v = _rb.linearVelocity; v.y = 0f;
        float ms = maxSpeed;
        if (v.sqrMagnitude > ms * ms)
            _rb.linearVelocity = new Vector3(v.normalized.x * ms, _rb.linearVelocity.y, v.normalized.z * ms);

        if (_up)
            _rb.linearDamping = _grounded ? _up.GetCurrentGroundDrag() : 0f;
    }

    void OnCollisionStay(Collision c) => _grounded = true;
    void OnCollisionExit(Collision c) => _grounded = false;
}
