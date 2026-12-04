using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public struct RunicEventData
{
    public RunicEventType EventType;
    public UnityEvent Callback;
}

public class RunicSpawn : MonoBehaviour
{
    [SerializeField] private string spawnId;
    [SerializeField] private RunicSpawnData runicData;
    [SerializeField] private Vector3 spawnPos;
    [SerializeField] private Quaternion spawnRotation;
    [Tooltip("how many times this runic creature can be captured/killed. 0 is infinite")]
    [SerializeField] private int max = 0;
    [Tooltip("how long it takes for the runic to reappear after capture/kill if not single spawn only.")]
    [SerializeField] private float respawnTime;
    [SerializeField] private bool spawnOnStart;
    [Tooltip("Adds to the spawn count when spawned instead of killed/captured.")]
    [SerializeField] private bool countOnSpawn;
    [SerializeField] private BehaviorState startingState = BehaviorState.Idle;
    [Tooltip("Events added to the spawned runic.")]
    [SerializeField] private RunicEventData[] runicEvents;

    private bool spawnedThisSceneLoad;

    public bool CanSpawn => WorldTimer.Instance.RespawnTimeCheck(spawnId) 
        && (RunicSpawnCoordinator.Instance.GetSpawnCount(spawnId) < max || max <= 0) 
        && !spawnedThisSceneLoad;

    void Start()
    {
        if (!spawnOnStart)
            return;

        if (SaveManager.Instance != null && SaveManager.Instance.PeekPendingLoad() != null)
            return;

        SpawnRunic();
    }

    public void SpawnOnStartAfterLoad()
    {
        if (spawnOnStart)
            SpawnRunic();
    }

    public void SpawnRunic()
    {
        if (runicData == null || (runicData.Species == null 
            && (!runicData.CustomStats || runicData.CustomModel == null)))
        {
            Debug.LogWarning("Runic Spawn: No runic data assigned.");
            return;
        }
        
        if (CanSpawn && runicData.Species != null 
            && RunicSpawnCoordinator.Instance != null)
        {
            Runic spawnedRunic = RunicSpawnCoordinator.Instance.SpawnRunic(
                runicData,
                spawnPos,
                spawnRotation,
                startingState);

            if (spawnedRunic == null)
                return;

            if (respawnTime > 0 && WorldTimer.Instance != null)
            {
                WorldTimer.Instance.RegisterRunicRespawnTimer(spawnId, respawnTime);
            }

            if (max > 0 && countOnSpawn)
            {
                RunicSpawnCoordinator.Instance.RegisterSpawn(spawnId);
            }

            if (runicEvents != null && spawnedRunic != null)
            {
                foreach (RunicEventData eventData in runicEvents)
                {
                    spawnedRunic.AddEvent(eventData.EventType, eventData.Callback);
                }
            }

            if (max > 0 && !countOnSpawn)
            {
                UnityEvent countSpawnEvent = new UnityEvent();
                countSpawnEvent.AddListener(CountSpawn);
                spawnedRunic.AddEvent(RunicEventType.OnCaptureDeath, countSpawnEvent);
            }

            spawnedThisSceneLoad = true;
        }
    }

    public void CountSpawn()
    {
        RunicSpawnCoordinator.Instance.RegisterSpawn(spawnId);
    }
}
