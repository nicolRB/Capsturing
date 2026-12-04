using TMPro;
using UnityEngine;

public class PlayerDevCommands : MonoBehaviour
{
    [SerializeField] private TextMeshPro amountDisplay;
    int amount = 1;

    public void DamageSummonedRunic()
    {
        if (PlayerController.Instance != null && PlayerController.Instance.SummonedRunic != null)
        {
            PlayerController.Instance.SummonedRunic.TakeDamage(amount);
        }
    }

    public void HealSummonedRunic()
    {
        if (PlayerController.Instance != null && PlayerController.Instance.SummonedRunic != null)
        {
            PlayerController.Instance.SummonedRunic.Heal(amount);
        }
    }

    public void IncreaseAmount()
    {
        amount++;
        amountDisplay.text = amount.ToString();
        Debug.Log("Amount increased to: " + amount);
    }

    public void DecreaseAmount()
    {
        amount--;
        amountDisplay.text = amount.ToString();
        if (amount < 1) amount = 1;
        Debug.Log("Amount decreased to: " + amount);
    }

    public void ReviveAllRunics()
    {
        if (RunicStorageManager.Instance != null)
        {
            RunicStorageManager.Instance.ReviveAllRunics();
        }
    }

    public void HealAllRunics()
    {
        if (RunicStorageManager.Instance != null)
        {
            RunicStorageManager.Instance.HealAllRunics();
        }
    }

    public void KillPlayer()
    {
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.Die();
        }
    }

    public void HealPlayer()
    {
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.FullHeal();
        }
    }

    public void ResetAllCooldowns()
    {
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.SpellcastingCoordinator.ResetCooldowns();
            PlayerController.Instance.SummonedRunic?.ResetSkillCooldowns();
        }
    }
}
