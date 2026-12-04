using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class RunicWheelIconUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private RunicWheelUI runicWheelScript;
    [SerializeField] private Image runicIcon;
    [SerializeField] private Image iconBackground;
    [SerializeField] private Sprite callbackSprite;
    [SerializeField] private Sprite downedSprite;
    [SerializeField] private GameObject icon;
    [SerializeField] private GameObject frame;
    [SerializeField] private string runicId;
    [SerializeField] private float angle;

    
    [SerializeField] private float originalScale;
    [SerializeField] private float hoverScale;
    [SerializeField] private float targetScale;
    [SerializeField] private Sprite normalSprite;
    private Color defaultBackgroundColor;
    private bool hasDefaultBackgroundColor;

    private void OnEnable()
    {
        if (runicWheelScript == null)
            runicWheelScript = FindFirstObjectByType<RunicWheelUI>();
            
        if (frame == null)
        frame = transform.Find("IconFrame")?.gameObject;

        if (icon == null)
            icon = transform.Find("IconMask/Icon")?.gameObject;

        if (runicIcon == null && icon != null)
            runicIcon = icon.GetComponent<Image>();

        if (iconBackground == null)
            iconBackground = transform.Find("IconMask/IconBackground")?.GetComponent<Image>();

        if (iconBackground != null && !hasDefaultBackgroundColor)
        {
            defaultBackgroundColor = iconBackground.color;
            hasDefaultBackgroundColor = true;
        }
    }

    void Update()
    {
        ScaleUpdate();
    }

    public void Setup(Sprite sprite, string id, float scale, float angle, bool summoned)
    {
        normalSprite = sprite;
        originalScale = scale;
        targetScale = scale;
        runicId = id;
        transform.localScale = new Vector3(scale, scale, scale);
        this.angle = angle;
        UpdateAngle();
        UpdateBackgroundColor();
        SetSummonedVisual(summoned);
    }

    private void UpdateBackgroundColor()
    {
        if (iconBackground == null)
            return;

        RunicStorageManager storage = RunicStorageManager.Instance;
        RunicSaveData runicData = storage != null ? storage.GetRunicById(runicId) : null;

        if (runicData != null && storage.TryGetSpeciesColor(runicData, out Color speciesColor))
            iconBackground.color = speciesColor;
        else
            iconBackground.color = defaultBackgroundColor;
    }

    public void SetSummonedVisual(bool summoned)
    {
        if (runicIcon != null)
        {
            if (summoned)
                runicIcon.sprite = callbackSprite;
            else if (RunicStorageManager.Instance != null 
                && RunicStorageManager.Instance.IsRunicDowned(runicId))
                runicIcon.sprite = downedSprite;
            else
                runicIcon.sprite = normalSprite;
        }
    }

    public void UpdateAngle()
    {
        Vector3 rotation = frame.transform.eulerAngles;
        rotation.z = angle;
        frame.transform.eulerAngles = rotation;
    }

    public void ScaleUpdate()
    {
        float scale = Mathf.Lerp(transform.localScale.x, targetScale, Time.deltaTime * 5f);
        transform.localScale = new Vector3(scale, scale, scale);
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        if (runicWheelScript != null && !string.IsNullOrEmpty(runicId) && runicIcon != null
            && runicIcon.sprite != downedSprite)
        {
            runicWheelScript.SelectRunic(runicId);
        }
        else if (runicIcon != null && runicIcon.sprite == downedSprite)
        {
            // wiggles icon to show that the runic is downed and cannot be selected
            StartCoroutine(WiggleIcon());
            Debug.Log($"Runic {runicId} is downed and cannot be selected.");
        }
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = new Vector3(originalScale, originalScale, originalScale);
        targetScale = originalScale * hoverScale;
        runicWheelScript.SetSymbolTargetAngle(angle);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = originalScale;
    }

    private IEnumerator WiggleIcon()
    {
        float wiggleDuration = 0.5f;
        float elapsedTime = 0f;
        float wiggleAmount = 10f; // degrees

        while (elapsedTime < wiggleDuration)
        {
            float angle = Mathf.Sin(elapsedTime * Mathf.PI * 4) * wiggleAmount; // 4 full wobbles
            frame.transform.localEulerAngles = new Vector3(0, 0, angle);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        frame.transform.localEulerAngles = Vector3.zero; // Reset rotation
    }
}