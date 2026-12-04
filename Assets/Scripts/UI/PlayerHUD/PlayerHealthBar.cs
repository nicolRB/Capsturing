using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    [SerializeField] private Image healthBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (healthBar == null)
        {
            foreach (Transform child in transform)
            {
                healthBar = child.GetComponentInChildren<Image>();
                if (healthBar != null)
                    break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (healthBar != null && PlayerController.Instance != null)
            healthBar.fillAmount = (float)PlayerController.Instance.CurrentHP / (float)PlayerController.Instance.MaxHP;
        else    
            Debug.LogError("Healthbar: player or healthbar missing / not referenced");
    }
}