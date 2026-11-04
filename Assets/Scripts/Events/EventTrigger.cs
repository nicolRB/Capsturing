using UnityEngine;
using Unity.Cinemachine;

[System.Serializable]
public struct EventStep
{
    [Tooltip("UI Prefab (Custom Canvas). Optional. If you have an EventStepPanel, you can wait for confirmation.")]
    public GameObject uiObjectPrefab;

    [Tooltip("Camera that the focus goes to during the step. Optional.")]
    public CinemachineCamera eventCamera;

    [Tooltip("Wait for the player to confirm in the panel (requires uiObjectPrefab with EventStepPanel).")]
    public bool waitForConfirm;

    [Tooltip("Duration in seconds when no confirmation is expected.")]
    public float duration;
}

[RequireComponent(typeof(Collider))]
public class EventTrigger : MonoBehaviour
{
    [SerializeField] private EventData eventData;
    [SerializeField] private EventStep[] steps;
    [SerializeField] private string playerTag = "Player";

    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (EventDirector.Instance == null) return;

        EventDirector.Instance.TryPlay(eventData, steps);
    }
}