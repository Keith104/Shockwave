using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonLook : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Camera cam;

    [Header("Settings")]
    [SerializeField] private float mouseSens = 0.1f;
    [SerializeField] private float stickSens = 100f;
    [SerializeField] private float minPitch = -85f;
    [SerializeField] private float maxPitch = 85f;

    [Header("Input Action Names")]
    [SerializeField] string lookActionName = "Look";

    float _pitch;
    InputAction _look;

    private void Start()
    {
        var pi = GetComponent<PlayerInput>();
        _look = pi.actions[lookActionName];
        if(!cam) cam = Camera.main;
        Vector3 e = cam.transform.localEulerAngles;
        _pitch = e.x > 180f ? e.x - 360f : e.x;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Vector2 look = _look.ReadValue<Vector2>();

        float yawDelta = look.x * mouseSens;
        float pitchDelta = -look.y * mouseSens;

        if(Gamepad.current != null && Gamepad.current.rightStick.IsActuated())
        {
            yawDelta = look.x * stickSens * Time.deltaTime;
            pitchDelta = -look.y * stickSens * Time.deltaTime;
        }

        transform.Rotate(0f, yawDelta, 0f, Space.Self);
        _pitch = Mathf.Clamp(_pitch + pitchDelta, minPitch, maxPitch);
        cam.transform.localEulerAngles = new Vector3(_pitch, 0f, 0f);
    }

}
