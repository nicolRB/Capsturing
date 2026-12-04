using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    [SerializeField] private bool startPlayerHere;

    private void Start()
    {
        if (!startPlayerHere)
            return;

        if (PlayerController.Instance == null)
        {
            Debug.LogWarning("PlayerSpawn não encontrou um PlayerController para posicionar.", this);
            return;
        }

        PlayerController.Instance.TeleportTo(transform.position, transform.rotation);
        PlayerController.Instance.AnimationCoordinator.ResetToIdle();
    }
}
