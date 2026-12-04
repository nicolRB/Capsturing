using UnityEngine;

[CreateAssetMenu(fileName = "NewEvent", menuName = "Event/New Event")]
public class EventData : ScriptableObject
{
    [Tooltip("Unique ID used to count and save shots. If empty, uses the asset name..")]
    [SerializeField] private string eventId;

    [Tooltip("How many times the event can be repeated. 0 = unlimited.")]
    [Min(0)]
    [SerializeField] private int maxTriggers = 1;

    [Tooltip("Game state while the event plays. PausedByTutorial freezes time. (Time.timeScale = 0).")]
    [SerializeField] private GameStateType stateDuringEvent = GameStateType.PausedByTutorial;

    [SerializeField] private bool skippable = true;

    public string EventId => string.IsNullOrEmpty(eventId) ? name : eventId;
    public int MaxTriggers => maxTriggers;
    public GameStateType StateDuringEvent => stateDuringEvent;
    public bool Skippable => skippable;
}