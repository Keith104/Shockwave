using UnityEngine;
using UnityEngine.Audio; 

public class ImpactResponder : MonoBehaviour
{
    public GameObject impactFx;
    public AudioClip impactClip;
    public float minSpeed = 2f;

    [Header("3D Audio Settings")]
    [Range(0f, 1f)] public float volume = 0.5f;
    [Range(0f, 1f)] public float spatialBlend = 1f; 
    public float minDistance = 1f;
    public float maxDistance = 20f;
    public AudioRolloffMode rolloffMode = AudioRolloffMode.Logarithmic;
    public float spread = 0f;
    public float dopplerLevel = 1f;
    public bool spatialize = false;

    [Header("Routing")]
    public AudioMixerGroup outputMixerGroup;

    void OnCollisionEnter(Collision c)
    {
        if (c.relativeVelocity.magnitude < minSpeed) return;

        Vector3 p = (c.contacts.Length > 0) ? c.contacts[0].point : transform.position;

        if (impactFx) Instantiate(impactFx, p, Quaternion.identity);
        if (impactClip) Play3DClipAtPoint(impactClip, p, volume);
    }

    void Play3DClipAtPoint(AudioClip clip, Vector3 pos, float vol)
    {
        var go = new GameObject("OneShot3D_Audio");
        go.transform.position = pos;

        var src = go.AddComponent<AudioSource>();
        src.clip = clip;
        src.volume = vol;

        src.spatialBlend = spatialBlend;   
        src.minDistance = minDistance;
        src.maxDistance = maxDistance;
        src.rolloffMode = rolloffMode;
        src.spread = spread;
        src.dopplerLevel = dopplerLevel;
        src.spatialize = spatialize;

        if (outputMixerGroup != null)
            src.outputAudioMixerGroup = outputMixerGroup; 

        src.Play();
        Destroy(go, clip.length + 0.05f);
    }
}
