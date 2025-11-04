// Assets/PowerUps/Scripts/PowerUpSpawner.cs
using System.Collections.Generic;
using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [Header("Points & Prefabs")]
    public Transform[] spawnPoints;            
    public PowerUpPickup pickupPrefab;         
    public List<PowerUpDefinition> candidates; 

    [Header("Rarity Controls (initial spawn only)")]
    [Range(0f, 1f)]
    public float spawnChancePerPoint = 0.25f;  
    [Min(0)]
    public int maxSpawns = 2;                 

    private readonly Dictionary<Transform, PowerUpPickup> _live =
        new Dictionary<Transform, PowerUpPickup>();

    void Start()
    {
        InitialSpawn();
    }


    public void InitialSpawn()
    {
        if (pickupPrefab == null || candidates == null || candidates.Count == 0 || spawnPoints == null)
            return;

        var points = new List<Transform>();
        for (int i = 0; i < spawnPoints.Length; i++)
            if (spawnPoints[i] != null) points.Add(spawnPoints[i]);

        if (points.Count == 0) return;

        Shuffle(points);

        int spawnBudget = Mathf.Clamp(maxSpawns, 0, points.Count);
        int spawned = 0;

        foreach (var p in points)
        {
            if (spawned >= spawnBudget) break;            
            if (Random.value > spawnChancePerPoint) continue;

            var def = PickWeightedRandom(candidates);
            if (def == null) continue;

            var pickup = Instantiate(pickupPrefab, p.position, p.rotation);
            pickup.Initialize(def);
            _live[p] = pickup;
            spawned++;
        }
    }

    PowerUpDefinition PickWeightedRandom(List<PowerUpDefinition> defs)
    {
        float total = 0f;
        for (int i = 0; i < defs.Count; i++)
            total += Mathf.Max(0f, defs[i].randomWeight);

        if (total <= 0f) return defs[defs.Count - 1];

        float r = Random.Range(0f, total);
        float accum = 0f;
        for (int i = 0; i < defs.Count; i++)
        {
            accum += Mathf.Max(0f, defs[i].randomWeight);
            if (r <= accum) return defs[i];
        }
        return defs[defs.Count - 1];
    }

    // Fisher–Yates shuffle
    static void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
