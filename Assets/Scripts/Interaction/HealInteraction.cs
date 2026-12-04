using UnityEngine;

public class HealInteraction : MonoBehaviour
{
    public void FullHealPlayer()
    {
        PlayerController.Instance.FullHeal();
    }

    public void ResHealRunics()
    {
        RunicStorageManager.Instance.HealReviveAllRunics();
    }
}
