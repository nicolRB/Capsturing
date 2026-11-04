using UnityEngine;

public class PlayerBootstrap : MonoBehaviour
{
    [SerializeField] private GameObject userPrefab;

    private void Start()
    {
        if (PlayerController.Instance != null)
            return;

        if (FindFirstObjectByType<PlayerController>() != null)
            return;

        if (userPrefab == null)
        {
            Debug.LogError("PlayerBootstrap precisa de um prefab de User.", this);
            return;
        }

        Instantiate(userPrefab);
    }
}