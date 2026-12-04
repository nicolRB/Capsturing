using UnityEngine;
using UnityEngine.InputSystem;

public class EventStepPanel : MonoBehaviour
{
    [Header("Input")]
    [Tooltip("Also confirm with Mouse1, Enter, F and Esc, besides the button.")]
    [SerializeField] private bool confirmWithInput = false;

    [Tooltip("Real-time seconds during which input is ignored after the panel appears, so it is not skipped by accident.")]
    [SerializeField] private float inputDelay = 0.25f;

    private float shownAt;

    public bool Confirmed { get; private set; }

    private void OnEnable()
    {
        shownAt = Time.unscaledTime;
    }

    // Update runs even with Time.timeScale = 0.
    private void Update()
    {
        if (Confirmed || !confirmWithInput) return;
        if (Time.unscaledTime - shownAt < inputDelay) return;

        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        // Mouse1, Enter and F confirm on press.
        bool pressed =
            (mouse != null && mouse.leftButton.wasPressedThisFrame) ||
            (keyboard != null && (
                keyboard.enterKey.wasPressedThisFrame ||
                keyboard.numpadEnterKey.wasPressedThisFrame ||
                keyboard.fKey.wasPressedThisFrame));

        // Esc confirms on RELEASE: the MenuManager opens the pause menu on Esc release,
        // and the event only ends after this frame's Updates, so it is still blocked then.
        bool escReleased = keyboard != null && keyboard.escapeKey.wasReleasedThisFrame;

        if (pressed || escReleased) Confirm();
    }

    public void Confirm()
    {
        Confirmed = true;
    }
}