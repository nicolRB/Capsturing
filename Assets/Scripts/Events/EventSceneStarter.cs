using UnityEngine;

[DefaultExecutionOrder(100)]
public class EventSceneStarter : MonoBehaviour
{
    [SerializeField] private GameEvent gameEvent;

    private void Start()
    {
        if (EventDirector.Instance == null)
        {
            Debug.LogWarning("EventSceneStarter: EventDirector not found in scene.", this);
            return;
        }

        gameEvent.Play();
    }
}