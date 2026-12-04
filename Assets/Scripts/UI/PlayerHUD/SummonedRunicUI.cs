using UnityEngine;
using UnityEngine.UI;

public class SummonedRunicUI : MonoBehaviour
{
    [SerializeField] private Image runicSprite;
    [SerializeField] private RunicHealthBarUI healthBar;
    [SerializeField] private RunicSkillsUI runicSkillsUI;
    [SerializeField] private Sprite defaultRunicSprite;

    void Awake()
    {
        if (healthBar == null)
            healthBar = GetComponentInChildren<RunicHealthBarUI>();

        if (runicSkillsUI == null)
            runicSkillsUI = GetComponentInChildren<RunicSkillsUI>(true);

        if (runicSkillsUI == null)
            Debug.LogWarning("Summoned Runic UI: Missing Runic Skills UI", this);

        if (runicSprite == null)
            runicSprite = transform.Find("RunicIcon/SpriteMask/RunicSprite").GetComponent<Image>();
    }

    public void SetRunic(Runic runic)
    {
        healthBar.SetRunic(runic);
        if (runicSkillsUI != null)
            runicSkillsUI.BuildSkillIcons();

        if (runic == null)
        {
            if (runicSprite != null) runicSprite.sprite = defaultRunicSprite;
            return;
        }

        if (runic.RunicIcon != null)
            runicSprite.sprite = runic.RunicIcon;
        else 
            runicSprite.sprite = defaultRunicSprite;
    }
}
