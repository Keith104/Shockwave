using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PickUpToastManager : MonoBehaviour
{
    public Transform toastRoot;
    public PowerUpToastItem toastPrefab;
    public float showSeconds = 2f;
    public float fadeSeconds = 0.25f;
    public int maxVisible = 3;

    Queue<PowerUpDefinition> q = new Queue<PowerUpDefinition>();
    bool showing;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject.transform.parent);
        PowerUpEvents.OnPicked += Enqueue;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        PowerUpEvents.OnPicked -= Enqueue;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene s, LoadSceneMode m)
    {
        
    }
    private void Enqueue(PowerUpDefinition def)
    {
        q.Enqueue(def);
        if (!showing) StartCoroutine(ShowRoutine());
    }

    IEnumerator ShowRoutine()
    {
        showing = true;
        while(q.Count > 0)
        {
            var def = q.Dequeue();
            if(toastRoot.childCount >= maxVisible) Destroy(toastRoot.GetChild(0).gameObject);
            var item = Instantiate(toastPrefab, toastRoot);
            item.Set("+ " + def.displayName, def.description);
            yield return item.Play(showSeconds, fadeSeconds);
        }

        showing = false;
    }
}
