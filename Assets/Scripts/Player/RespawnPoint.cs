using UnityEngine;

public class RespawnPoint : MonoBehaviour {
    [SerializeField] string respawnPointId;

    public string RespawnPointId => respawnPointId;

    public void SetRespawnPoint()
    {
        GameOver.Instance.SetNewRespawnPoint(respawnPointId);
    }
}