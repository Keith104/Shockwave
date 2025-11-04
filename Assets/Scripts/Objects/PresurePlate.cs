using System.Collections.Generic;
using UnityEngine;

public class PresurePlate : MonoBehaviour
{
    [Header("Who can activate")]
    [SerializeField] private LayerMask activatorLayers;

    [Header("Target")]
    [SerializeField] private DoorController door;
    [SerializeField] private int requiredCount = 1;

    HashSet<Collider> _inside = new HashSet<Collider>();

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & activatorLayers) == 0) return;
        _inside.Add(other);
        door.SetOpen(_inside.Count >= requiredCount);
    }

    private void OnTriggerExit(Collider other)
    {
        if(_inside.Remove(other))
            door.SetOpen(_inside.Count >= requiredCount);
    }
}
