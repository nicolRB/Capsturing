using System.Collections;
using UnityEngine;

public static class GameSessionLoader
{
    public static IEnumerator ApplyPendingLoad()
    {
        if (SaveManager.Instance == null
            || !SaveManager.Instance.TryConsumePendingLoad(out SaveDataContainer pending))
            yield break;
 
        PlayerController player = PlayerController.Instance;
        if (player != null)
            yield return player.LoadPlayerData(pending);

        if (RunicStorageManager.Instance != null)
            RunicStorageManager.Instance.LoadPartyData(pending);

        if (EventDirector.Instance != null)
            EventDirector.Instance.LoadSaveData(pending.eventCounts);

        if (GameOver.Instance != null)
            GameOver.Instance.SetNewRespawnPoint(pending.respawnData);

        if (WorldTimer.Instance != null)
            WorldTimer.Instance.LoadFromSaveData(pending);

        if (RunicSpawnCoordinator.Instance != null)
        {
            RunicSpawnCoordinator.Instance.LoadSpawnCounts(pending.runicSpawnDatas);

            foreach (RunicSpawn spawn in Object.FindObjectsByType<RunicSpawn>(FindObjectsSortMode.None))
                spawn.SpawnOnStartAfterLoad();
        }
    }
}