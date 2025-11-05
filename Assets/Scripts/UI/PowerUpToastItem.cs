using System.Collections;
using UnityEngine;
using TMPro;

public class PowerUpToastItem : MonoBehaviour
{
    public TMP_Text title;
    public TMP_Text subtitle;
    public CanvasGroup group;

    public void Set(string t, string s)
    {
        if (title) title.text = t;
        if(subtitle) subtitle.text = s;
        if (group) group.alpha = 0f;
    }

    public IEnumerator Play(float show, float fade)
    {
        float t = 0f;
        while (t < fade) { t += Time.unscaledDeltaTime; group.alpha = Mathf.Clamp01(t / fade); yield return null; }
        group.alpha = 1f;
        float h = 0f;
        while (h < show) { h += Time.unscaledDeltaTime; yield return null; }
        t = 0f;
        while(t < fade) { t += Time.unscaledDeltaTime; group.alpha = 1f - Mathf.Clamp01(t / fade); yield return null; }
        Destroy(gameObject);
    }
}
