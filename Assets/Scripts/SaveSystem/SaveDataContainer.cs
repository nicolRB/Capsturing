using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public struct EventCountSaveData
{
    public string eventId;
    public int count;
}

[Serializable]
public struct RespawnData
{
    public int respawnSceneIndex;
    public string respawnLocationId;
}

[Serializable]
public struct RunicRespawnData
{
    public string spawnId;
    public int spawnAmount;
    public float timeToRespawn;
}

[Serializable]
public class SaveDataContainer
{
    [Header("Player State")]
    public float[] playerPosition = new float[3];
    public float playerRotation;
    public int playerMaxHP;
    public int playerHP;
    public int sceneIndex;
    public RespawnData respawnData;
    public float savePlayTime;
    public List<string> spellsLearnt = new List<string>();
    public List<float> spellCooldownList = new List<float>();
    public List<RunicSaveData> boxStorage = new List<RunicSaveData>();
    public List<string> partyIds = new List<string>();
    public List<EventCountSaveData> eventCounts = new List<EventCountSaveData>();
    public List<RunicRespawnData> runicSpawnDatas = new List<RunicRespawnData>();


    // Initialize a new save with the default player and world state.
    public SaveDataContainer()
    {
        playerPosition[0] = 0f;
        playerPosition[1] = 1f;
        playerPosition[2] = 0f;
        playerRotation = 0f;
        playerMaxHP = 100;
        playerHP = 100;
        sceneIndex = 0;
        savePlayTime = 0;
        spellsLearnt = new List<string>();
        spellCooldownList = new List<float>();
        boxStorage = new List<RunicSaveData>();
        partyIds = new List<string>();
        eventCounts = new List<EventCountSaveData>();
        runicSpawnDatas = new List<RunicRespawnData>();
        respawnData = new RespawnData
        {
            respawnSceneIndex = 0,
            respawnLocationId = "StartPoint"
        };
    }
}