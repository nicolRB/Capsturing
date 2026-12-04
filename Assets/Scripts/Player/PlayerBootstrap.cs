using UnityEngine;

[DefaultExecutionOrder(-50)]
public class PlayerBootstrap : MonoBehaviour
{
    [SerializeField] private GameObject userPrefab;
    [SerializeField] private GameObject gameOverPrefab;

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

        PlayerSpawn spawn = FindFirstObjectByType<PlayerSpawn>();

        if (spawn != null)
            Instantiate(userPrefab, spawn.transform.position, spawn.transform.rotation);
        else
            Instantiate(userPrefab);

        if (gameOverPrefab == null)
        {
            Debug.LogError("PlayerBootstrap precisa de um prefab de GameOver.", this);
            return;
        }

        if (FindFirstObjectByType<GameOver>() == null)
            Instantiate(gameOverPrefab);
    }
}