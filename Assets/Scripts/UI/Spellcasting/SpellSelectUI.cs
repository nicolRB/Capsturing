using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class SpellSelectUI : MonoBehaviour
{
    [Header("Spell Selection")]
    [Tooltip("Horizontal spacing between spell icons.")]
    [SerializeField] private float iconSpacing = 100f;
    [Tooltip("Scale applied to each spell icon.")]
    [SerializeField] private float iconScale = 0.91f;
    [Tooltip("Vertical offset applied to the selected spell icon.")]
    [SerializeField] private float selectionIndicatorOffset = 10f;
    private readonly List<Transform> spellIcons = new List<Transform>();

    [Header("Cooldown Visuals")]
    [SerializeField] private Color cooldownTint = new Color(0.25f, 0.25f, 0.25f, 1f);

    [Header("References")]
    [SerializeField] private SpellcastingCoordinator spellcastingCoordinator;
    [SerializeField] private GameObject spellIconPrefab; // Prefab for the spell icon UI element

    void Start()
    {
        if (spellcastingCoordinator == null) spellcastingCoordinator = FindFirstObjectByType<SpellcastingCoordinator>();

        if (spellIconPrefab == null) Debug.LogError("SpellSelectUI: Spell icon prefab is not assigned.");
    }

    void Update()
    {
        if (spellcastingCoordinator != null)
        {
            UpdateSelectionIndicator(spellcastingCoordinator.SpellIndex);
            UpdateCoolDownTimers();
        }   
    }

    public void Setup(SpellcastingCoordinator spellcastingCoordinator){
        this.spellcastingCoordinator = spellcastingCoordinator;
    }

    public void UpdateSpellList()
    {
        // Clear existing spell icons.
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
        spellIcons.Clear();

        // Create icons from the Spells registered by the coordinator.
        if (spellcastingCoordinator.Spells != null)
        {
            foreach (var spell in spellcastingCoordinator.Spells)
            {
                GameObject spellSelectIcon = Instantiate(spellIconPrefab, transform);
                Image spellIconImage = spellSelectIcon.transform.Find("SpellIcon").GetComponent<Image>();
                if (spellIconImage != null)
                {
                    spellIconImage.sprite = spell.SpellIcon;
                }
                spellSelectIcon.transform.localScale = Vector3.one * iconScale;
                spellIcons.Add(spellSelectIcon.transform);
            }
        }

        ArrangeSpellIcons();
    }

    // Position spell icons along a centered horizontal line.
    public void ArrangeSpellIcons()
    {
        float totalWidth = (spellIcons.Count - 1) * iconSpacing;
        float startX = -totalWidth / 2f;

        for (int i = 0; i < spellIcons.Count; i++)
        {
            Transform spellIconTransform = spellIcons[i];
            if (spellIconTransform != null)
            {
                spellIconTransform.localPosition = new Vector3(startX + i * iconSpacing, 0f, 0f);
            }
        }
    }

    // Smoothly move the selected spell icon by the configured offset.
    public void UpdateSelectionIndicator(int selectedIndex)
    {
        for (int i = 0; i < spellIcons.Count; i++)
        {
            Transform spellIconTransform = spellIcons[i];
            if (spellIconTransform != null)
            {
                Vector3 targetPosition = new Vector3(spellIconTransform.localPosition.x, (i == selectedIndex) 
                ? selectionIndicatorOffset : 0f, 0f);
                spellIconTransform.localPosition = Vector3.Lerp(spellIconTransform.localPosition, targetPosition, 
                Time.deltaTime * 10f);
            }
        }
    }

    void UpdateCoolDownTimers()
    {
        for (int i = 0; i < spellIcons.Count; i++)
        {
            TextMeshProUGUI coolDownTime = spellIcons[i].Find("CoolDownTime").GetComponent<TextMeshProUGUI>();
            Image icon = spellIcons[i].Find("SpellIcon").GetComponent<Image>();
            float cooldownRemaining = spellcastingCoordinator.GetSpellCooldown(i);
            if (cooldownRemaining <= 0)
            {
                icon.color = Color.white;
                coolDownTime.text = "";
            }
            else
            {
                icon.color = cooldownTint;
                coolDownTime.text = cooldownRemaining.ToString("F0");
            }
        }
    }
}
