using UnityEngine;

/// <summary>
/// Plays an event as soon as the scene starts, respecting the EventData trigger limit.
/// The high execution order makes this Start run after MenuManager.Start and
/// GameFlowManager.Start, which apply the Playing state and restore the save counts.
/// So the event (state, frozen player, intro camera) takes over in the very first frame,
/// with no frame of mouse look before it.
/// </summary>
[DefaultExecutionOrder(100)]
public class EventSceneStarter : MonoBehaviour
{
    [SerializeField] private EventData eventData;
    [SerializeField] private EventStep[] steps;

    private void Start()
    {
        if (EventDirector.Instance == null)
        {
            Debug.LogWarning("EventSceneStarter: EventDirector not found in scene.", this);
            return;
        }

        EventDirector.Instance.TryPlay(eventData, steps);
    }
}