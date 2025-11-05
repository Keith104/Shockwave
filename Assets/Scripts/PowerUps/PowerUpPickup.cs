using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(Collider))]
public class PowerUpPickup : MonoBehaviour
{
    public PowerUpDefinition definition;

    [Header("FX")]
    public GameObject pickupFx;
    public AudioClip pickupClip;

    [Header("Audio Routing")]
    public AudioMixerGroup outputMixerGroup; 
    [Range(0f, 1f)] public float volume = 1f;
    [Range(0f, 1f)] public float spatialBlend = 1f;
    public float minDistance = 1f;
    public float maxDistance = 20f;
    public AudioRolloffMode rolloffMode = AudioRolloffMode.Logarithmic;

    Transform _modelRoot;

    void Awake()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = true;
        _modelRoot = new GameObject("ModelRoot").transform;
        _modelRoot.SetParent(transform, false);
    }

    public void Initialize(PowerUpDefinition def)
    {
        definition = def;
        foreach (Transform c in _modelRoot) Destroy(c.gameObject);

        if (def && def.worldModelPrefab)
            Instantiate(def.worldModelPrefab, _modelRoot.position, _modelRoot.rotation, _modelRoot);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!definition) return;
        if (!other.CompareTag("Player")) return;

        var upgrades = other.GetComponent<PlayerUpgrades>();
        if (upgrades && upgrades.ApplyPowerUp(definition))
        {
            if (pickupFx) Instantiate(pickupFx, transform.position, Quaternion.identity);
            if (pickupClip) Play3DClipAtPoint(pickupClip, transform.position, volume);
            PowerUpEvents.Raise(definition);
            Destroy(gameObject);
        }
    }

    void Play3DClipAtPoint(AudioClip clip, Vector3 pos, float vol)
    {
        var go = new GameObject("OneShot3D_PickupAudio");
        go.transform.position = pos;

        var src = go.AddComponent<AudioSource>();
        src.clip = clip;
        src.volume = vol;

        // 3D settings
        src.spatialBlend = spatialBlend; 
        src.minDistance = minDistance;
        src.maxDistance = maxDistance;
        src.rolloffMode = rolloffMode;

        // route to mixer group if assigned
        if (outputMixerGroup != null)
            src.outputAudioMixerGroup = outputMixerGroup; 

        src.Play();
        Destroy(go, clip.length + 0.05f);
    }
}
