using UnityEngine;
using System.Collections.Generic;

public class WorldTimer : MonoBehaviour
{
    [SerializeField] private float totalPlayTime;
    [SerializeField] private Dictionary<string, float> respawnTimers = new Dictionary<string, float>();    
    public static WorldTimer Instance { get; private set; }

    public float TotalPlayTime => totalPlayTime;

    void Update()
    {
        totalPlayTime += Time.deltaTime;
    }

    void Awake()
    {
        // Singleton pattern implementation
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void RegisterRunicRespawnTimer(string spawnId, float respawnTime)
    {
        float timeUntilRespawn = Time.time + respawnTime;
        respawnTimers[spawnId] = timeUntilRespawn;
    }

    public bool RespawnTimeCheck(string spawnId)
    {
        if (!respawnTimers.ContainsKey(spawnId)) return true;

        return Time.time >= respawnTimers[spawnId];
    }

    public float GetTimeUntilRespawn(string spawnId)
    {
        if (!respawnTimers.ContainsKey(spawnId)) return 0f;

        float timeLeft = respawnTimers[spawnId] - Time.time;
        return Mathf.Max(timeLeft, 0f);
    }

    public void ResetForNewGame()
    {
        totalPlayTime = 0f;
        respawnTimers.Clear();
    }

    public void LoadFromSaveData(SaveDataContainer data)
    {
        respawnTimers.Clear();

        if (data.runicSpawnDatas != null)
        {
            foreach (var runicData in data.runicSpawnDatas)
            {
                float timeUntilRespawn = Time.time + runicData.timeToRespawn;
                respawnTimers[runicData.spawnId] = timeUntilRespawn;
            }
        }
    }
}