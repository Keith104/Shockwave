using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField] private Vector3 openOffset = new Vector3(0, 3f, 0);
    [SerializeField] private float speed = 6f;

    private Vector3 _closePos;
    bool _open;

    private void Awake() => _closePos = transform.position;
    public void SetOpen(bool open) => _open = open;

    private void Update()
    {
        Vector3 target = _open ? _closePos + openOffset : _closePos;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }
}
