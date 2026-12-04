using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EventDirector : MonoBehaviour
{
    public static EventDirector Instance { get; private set; }

    [Tooltip("Priority is given to the step camera. It needs to be greater than the gameplay camera.")]
    [SerializeField] private int eventCameraPriority = 100;

    [SerializeField] private GameObject skipButton;

    // How many times has each event been triggered (key = EventData.EventId).
    private readonly Dictionary<string, int> triggerCounts = new Dictionary<string, int>();
    private bool isPlaying;

    public bool IsPlaying => isPlaying;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"EventDirector duplicated in '{name}'. Keeping '{Instance.name}'.", this);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public int GetTriggerCount(string eventId)
    {
        return triggerCounts.TryGetValue(eventId, out int count) ? count : 0;
    }

    public bool CanPlay(EventData data)
    {
        if (data == null || isPlaying) return false;
        if (data.MaxTriggers <= 0) return true; // unlimited
        return GetTriggerCount(data.EventId) < data.MaxTriggers;
    }

    public bool TryPlay(EventData data, EventStep[] steps)
    {
        if (!CanPlay(data)) return false;

        triggerCounts[data.EventId] = GetTriggerCount(data.EventId) + 1;
        StartCoroutine(PlayRoutine(data, steps));
        return true;
    }

    private IEnumerator PlayRoutine(EventData data, EventStep[] steps)
    {
        isPlaying = true;
        SkipCutscene skip = null;
        if (data.Skippable)
            skip = Instantiate(skipButton).GetComponent<SkipCutscene>();

        foreach (EventStep step in steps)
        {
            // Camera: activates the object and raises priority, CinemachineBrain creates the blend.
            int previousPriority = 0;
            if (step.eventCamera != null)
            {
                if (!step.eventCamera.gameObject.activeSelf)
                    step.eventCamera.gameObject.SetActive(true);
                previousPriority = step.eventCamera.Priority;
                step.eventCamera.Priority = eventCameraPriority;
            }

            // UI
            GameObject uiInstance = null;
            EventStepPanel panel = null;
            if (step.uiObjectPrefab != null)
            {
                uiInstance = Instantiate(step.uiObjectPrefab);
                panel = uiInstance.GetComponent<EventStepPanel>();
            }

            // HUD
            if (step.hideHud && step.smoothHudHide && PlayerController.Instance != null)
                yield return PlayerController.Instance.HUD.SmoothHideHud(true);
            else if (step.hideHud && PlayerController.Instance != null)
                PlayerController.Instance.HUD.InstantHideHud(true);

            foreach (UnityEvent unityEvent in step.events)
            {
                unityEvent.Invoke();
            }

            // Awaits confirmation only if there is a panel to confirm.
            bool waitForConfirm = step.waitForConfirm && panel != null;

            // Confirmation steps use the tutorial state unless configured to use the event's state.
            GameStateType stepState = waitForConfirm && !step.useEventStateWhileWaitingForConfirm
                ? GameStateType.PausedByTutorial
                : data.StateDuringEvent;
            ApplyState(stepState);

            // unscaledDeltaTime: works even when Time.timeScale = 0.
            float elapsed = 0f;
            while ((!skip || !skip.Skipped) && 
                (waitForConfirm ? !panel.Confirmed : elapsed < step.duration))
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            if (uiInstance != null) Destroy(uiInstance);
            if (step.eventCamera != null) step.eventCamera.Priority = previousPriority;

            if (step.revealHud && step.smoothHudReveal && PlayerController.Instance != null)
                yield return PlayerController.Instance.HUD.SmoothHideHud(false);
            else if (step.revealHud && PlayerController.Instance != null)
                PlayerController.Instance.HUD.InstantHideHud(false);

            if ((skip && skip.Skipped && data.Skippable) || (!skip && data.Skippable)) break;
        }

        if (skip != null) Destroy(skip.gameObject);
        ApplyState(GameStateType.Playing);
        isPlaying = false;
    }

    // Applies the global state and freezes the player during cinematics
    // (PausedByCinematic keeps timeScale at 1, so the player would still be able to move).
    private void ApplyState(GameStateType state)
    {
        GameFlowManager.Instance.SetState(state);
        if (PlayerController.Instance != null)
            PlayerController.Instance.SetFrozen(state == GameStateType.PausedByCinematic);
    }

    // --- Save System Integration ---

    public List<EventCountSaveData> GetSaveData()
    {
        var list = new List<EventCountSaveData>(triggerCounts.Count);
        foreach (var pair in triggerCounts)
            list.Add(new EventCountSaveData { eventId = pair.Key, count = pair.Value });
        return list;
    }

    // Always call this when starting a game session: with a save (load)
    // or with null (new game), to clear counts from the previous session.
    public void LoadSaveData(List<EventCountSaveData> data)
    {
        triggerCounts.Clear();
        if (data == null) return; // new game or old save without this field
        foreach (var entry in data)
            triggerCounts[entry.eventId] = entry.count;
    }

    public void ResetAllEventCounts()
    {
        triggerCounts.Clear();
    }
}