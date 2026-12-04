using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.Events;

[System.Serializable]
public struct EventStep
{
    [Tooltip("UI Prefab (Custom Canvas). Optional. If you have an EventStepPanel, you can wait for confirmation.")]
    public GameObject uiObjectPrefab;

    [Tooltip("Camera that the focus goes to during the step. Optional.")]
    public CinemachineCamera eventCamera;

    [Tooltip("Wait for the player to confirm in the panel (requires uiObjectPrefab with EventStepPanel).")]
    public bool waitForConfirm;

    [Tooltip("When waiting for confirmation, use EventData's state instead of forcing PausedByTutorial.")]
    public bool useEventStateWhileWaitingForConfirm;

    [Tooltip("Duration in seconds when no confirmation is expected.")]
    public float duration;

    [Header("PlayerHud")]
    public bool hideHud;
    public bool smoothHudHide;
    public bool revealHud;
    public bool smoothHudReveal;
    
    [Header("More Events")]
    public UnityEvent[] events;
}

public class GameEvent : MonoBehaviour
{
    [SerializeField] private EventStep[] steps;
    [SerializeField] private EventData eventData;

    public EventStep[] Steps => steps;
    public EventData Data => eventData;

    public void Play()
    {
        if (EventDirector.Instance == null)
        {
            Debug.LogWarning("GameEvent: EventDirector not found in scene.", this);
            return;
        }
        EventDirector.Instance.TryPlay(eventData, steps);
    }
}
