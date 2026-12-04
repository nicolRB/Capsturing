using UnityEngine;
using TMPro;

public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private Camera cam;
    [SerializeField] private RectTransform prompt;      // raiz: ícone do F + texto
    [SerializeField] private TMP_Text promptLabel;      // opcional

    void Start()
    {
        if (cam == null) cam = Camera.main;
        if (playerInteraction == null)
            playerInteraction = FindFirstObjectByType<PlayerInteraction>();
        prompt.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        Interactable target = playerInteraction != null ? playerInteraction.CurrentInteractable : null;
        if (target == null)
        {
            SetVisible(false);
            return;
        }

        Vector3 screenPos = cam.WorldToScreenPoint(target.GetPromptPosition());
        if (screenPos.z <= 0f) // atrás da câmera
        {
            SetVisible(false);
            return;
        }

        prompt.position = screenPos;
        if (promptLabel != null) promptLabel.text = target.InteractionPrompt;
        SetVisible(true);
    }

    void SetVisible(bool visible)
    {
        if (prompt.gameObject.activeSelf != visible)
            prompt.gameObject.SetActive(visible);
    }
}