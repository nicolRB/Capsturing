using UnityEngine;
using UnityEngine.Events;

public enum SFXType
{
    None,
    Local,
    Global
}

public class Interactable : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private string interactionPrompt = "Interagir";
    [SerializeField] private UnityEvent onInteract;

    [Header("Prompt")]
    [SerializeField] private Transform promptAnchor; // optional: child anchor for the prompt icon
    [SerializeField] private Vector3 promptOffset = new Vector3(0f, 0.5f, 0f);

    [Header("SFX")]
    [SerializeField] private AudioClip interactSFX;
    [SerializeField] private float sfxVolume = 1f;
    [SerializeField] private SFXType sfxType = SFXType.Local;

    public string InteractionPrompt => interactionPrompt;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (interactSFX != null && audioSource == null)
            Debug.LogWarning("Interactable has an interaction SFX assigned but no AudioSource.", this);
    }

    // Called by PointTargetScript when player presses the interact button
    public void Interact()
    {
        if (interactSFX != null)
        {
            switch (sfxType)
            {
                case SFXType.Local:
                    if (audioSource != null)
                        audioSource.PlayOneShot(interactSFX, SettingsManager.ScaleSfxVolume(sfxVolume));
                    else
                        Debug.LogWarning("Interactable: Local SFX is assigned but no AudioSource is attached.", this);
                    break;
                case SFXType.Global:
                    if (SFXPlayer.Instance != null)
                        SFXPlayer.Instance.Play2DSFX(interactSFX, sfxVolume);
                    else
                        Debug.LogWarning("Interactable: SFXPlayer instance not found.", this);
                    break;
            }
        }
        onInteract?.Invoke();
    }

    public void SetInteractionTarget(UnityEvent newEvent)
    {
        onInteract = newEvent;
    }

    public Vector3 GetPromptPosition()
    {
        if (promptAnchor != null) return promptAnchor.position;

        Collider col = GetComponentInChildren<Collider>();
        Vector3 basePos = col != null ? col.bounds.center : transform.position;
        return basePos + promptOffset;
    }
}