using UnityEngine;
using TMPro;
using System.Collections;

public class SpellNamePopup : MonoBehaviour
{
    [Header("Popup Settings")]
    [Tooltip("The duration for which the spell name popup will be displayed (fade and disappear, drifting up).")]
    [SerializeField] private float displayDuration = 0.4f;
    [SerializeField] private float driftSpeed = 0.5f;

    [Header("References")]
    [SerializeField] private TextMeshProUGUI spellNameText;

    private RectTransform popupRectTransform;
    private Vector2 initialAnchoredPosition;
    private Color initialTextColor;
    private Coroutine displayCoroutine;

    private void Awake()
    {
        if (spellNameText == null)
            spellNameText = GetComponentInChildren<TextMeshProUGUI>();

        popupRectTransform = transform as RectTransform;
        if (spellNameText == null || popupRectTransform == null)
        {
            Debug.LogWarning("SpellNamePopup requires a TextMeshProUGUI and a RectTransform.", this);
            enabled = false;
            return;
        }

        initialAnchoredPosition = popupRectTransform.anchoredPosition;
        initialTextColor = spellNameText.color;
        HidePopup();
    }

    public void ShowSpellName(string spellName)
    {
        if (!enabled || string.IsNullOrWhiteSpace(spellName))
            return;

        if (displayCoroutine != null)
            StopCoroutine(displayCoroutine);

        displayCoroutine = StartCoroutine(DisplaySpellName(spellName));
    }

    private IEnumerator DisplaySpellName(string spellName)
    {
        spellNameText.text = spellName;
        spellNameText.enabled = true;
        spellNameText.color = initialTextColor;
        popupRectTransform.anchoredPosition = initialAnchoredPosition;

        if (displayDuration <= 0f)
        {
            HidePopup();
            displayCoroutine = null;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < displayDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / displayDuration);
            popupRectTransform.anchoredPosition =
                initialAnchoredPosition + Vector2.up * (driftSpeed * elapsed);
            spellNameText.color = new Color(
                initialTextColor.r,
                initialTextColor.g,
                initialTextColor.b,
                initialTextColor.a * (1f - progress));
            yield return null;
        }

        HidePopup();
        displayCoroutine = null;
    }

    private void HidePopup()
    {
        spellNameText.text = string.Empty;
        spellNameText.color = initialTextColor;
        spellNameText.enabled = false;
        popupRectTransform.anchoredPosition = initialAnchoredPosition;
    }
}
