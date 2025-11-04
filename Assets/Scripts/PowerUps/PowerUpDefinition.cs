using UnityEngine;

public enum PowerUpCategory
{
    Mobility,
    Shockwave,
    Utility
}

[CreateAssetMenu(menuName = "PowerUps/PowerUp Definition", fileName = "PU_New")]
public class PowerUpDefinition : ScriptableObject
{
    [Header("Identity")]
    public string id = "pu_id";
    public string displayName = "Readable Name";
    [TextArea] public string description;
    [Range(0f, 1f)] public float randomWeight = 1f;

    [Header("Pickup Presentation")]
    public GameObject worldModelPrefab;

    [Header("Stacking")]
    public bool stackable = false;
    [Min(1)] public int maxStacks = 1;

    [Header("Category (for organization only)")]
    public PowerUpCategory category = PowerUpCategory.Mobility;

    // EFFECT FIELDS
    [Header("Mobility")]
    public bool grantWASD = false;
    public float addAccel = 0f;
    public float addMaxSpeed = 0f;
    public float airControlFactor = -1f;

    [Header("Shockwave")]
    public float cooldownMultiplier = 1f;
    public float radiusMultiplier = 1f;
    public float forceMultiplier = 1f;

    [Header("Utility Toggles")]
    public bool stickyBoots = false;
    public float groundedDragAdd = 0f;
}
