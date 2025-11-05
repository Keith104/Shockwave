using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PowerUpState : MonoBehaviour
{
    [Serializable] public class Stack { public string id; public int count; }
    [Serializable] class SaveData { public List<Stack> stacks = new List<Stack>(); }

    public List<PowerUpDefinition> allDefinitions = new List<PowerUpDefinition>();

    Dictionary<string, int> stacks = new Dictionary<string, int>();
    const string SAVE_KEY = "PU_SAVE_V1";

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Load();
        PowerUpEvents.OnPicked += RecordAndSave;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        PowerUpEvents.OnPicked -= RecordAndSave;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void RecordAndSave(PowerUpDefinition def)
    {
        if (!stacks.TryGetValue(def.id, out var c)) c = 0;
        stacks[def.id] = c + 1;
        Save();
    }

    void OnSceneLoaded(Scene s, LoadSceneMode m)
    {
        var upgrades = FindFirstObjectByType<PlayerUpgrades>();
        if (!upgrades) return;
        foreach (var kv in stacks)
        {
            var def = FindById(kv.Key);
            if (!def) continue;
            for (int i = 0; i < kv.Value; i++) upgrades.ApplyPowerUp(def);
        }
    }

    PowerUpDefinition FindById(string id)
    {
        for (int i = 0; i < allDefinitions.Count; i++)
            if (allDefinitions[i] && allDefinitions[i].id == id) return allDefinitions[i];
        return null;
    }

    void Save()
    {
        var data = new SaveData();
        foreach (var kv in stacks) data.stacks.Add(new Stack { id = kv.Key, count = kv.Value });
        var json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
    }

    void Load()
    {
        stacks.Clear();
        var json = PlayerPrefs.GetString(SAVE_KEY, "");
        if (string.IsNullOrEmpty(json)) return;
        var data = JsonUtility.FromJson<SaveData>(json);
        if (data == null || data.stacks == null) return;
        for (int i = 0; i < data.stacks.Count; i++)
            stacks[data.stacks[i].id] = Mathf.Max(0, data.stacks[i].count);
    }

    public void ClearAll()
    {
        stacks.Clear();
        PlayerPrefs.DeleteKey(SAVE_KEY);
    }
}
