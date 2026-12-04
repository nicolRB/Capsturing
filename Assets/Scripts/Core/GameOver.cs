using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class GameOver : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float panelFadeInStart;
    [SerializeField] private float panelFadeInTime;
    [SerializeField] private float contentFadeInStart;
    [SerializeField] private float contentFadeInTime;

    [Header("Respawn")]
    [SerializeField] private int respawnPointScene;
    [SerializeField] private string respawnPointId;

    [Header("SoundTracks")]
    [SerializeField] private AudioClip gameOverTrack;
    [SerializeField] private float delayBeforeGameOverMusic = 0.5f;

    [Header("References")]
    [SerializeField] private Image gameOverPanel;
    [SerializeField] private CanvasGroup content;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button loadLastSaveButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button exitButton;

    private float timer;
    private float panelOpactity;
    private float contentOpacity;

    public static GameOver Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"GameOver duplicated in '{name}'. Keeping '{Instance.name}'.", this);
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public IEnumerator FadeInGameOverScreen()
    {
        Debug.Log("Fading In Game Over Screen");

        timer = 0f;
        panelOpactity = 0f;
        contentOpacity = 0f;

        gameOverPanel.gameObject.SetActive(true);
        content.gameObject.SetActive(true);

        while (timer < panelFadeInStart + panelFadeInTime)
        {
            timer += Time.deltaTime;

            if (timer >= panelFadeInStart)
            {
                float t = Mathf.Clamp01((timer - panelFadeInStart) / panelFadeInTime);
                panelOpactity = Mathf.Lerp(0f, 1f, t);
                gameOverPanel.color = new Color(gameOverPanel.color.r, gameOverPanel.color.g, gameOverPanel.color.b, panelOpactity);
            }

            if (timer >= contentFadeInStart)
            {
                float t = Mathf.Clamp01((timer - contentFadeInStart) / contentFadeInTime);
                contentOpacity = Mathf.Lerp(0f, 1f, t);
                content.alpha = contentOpacity;
            }

            yield return null;
        }

        // Ensure final opacity values are set
        gameOverPanel.color = new Color(gameOverPanel.color.r, gameOverPanel.color.g, gameOverPanel.color.b, 1f);
        content.alpha = 1f;
    }

    public IEnumerator PlayGameOverMusicAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeGameOverMusic);

        if (gameOverTrack != null && SoundtrackPlayer.Instance != null)
        {
            AudioSource audioSource = SoundtrackPlayer.Instance.GetComponent<AudioSource>();
            if (audioSource != null)
            {
                audioSource.clip = gameOverTrack;
                audioSource.Play();
            }
            else
            {
                Debug.LogWarning("GameOver: No AudioSource found on SoundtrackPlayer.");
            }
        }
        else
        {
            Debug.LogWarning("GameOver: No Game Over music assigned or SoundtrackPlayer instance not found.");
        }
    }

    public void Continue()
    {
        if (SceneChanger.Instance != null)
        {
            SceneChanger.Instance.LoadSceneAtRespawn(respawnPointScene, respawnPointId);
            ResetGameOverCanvas();
        }
        else
        {
            continueButton.interactable = false;
            menuButton.interactable = false;
            Debug.LogError("GameOver: Scene Changer Instance not found.");
        }
    }

    public void LoadLastSave()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("GameOver: SaveManager instance not found.", this);
            loadLastSaveButton.interactable = false;
            return;
        }

        string saveFile = SaveManager.Instance.GetMostRecentSaveFile();
        if (string.IsNullOrEmpty(saveFile))
        {
            Debug.LogWarning("GameOver: No save file is available to continue.");
            loadLastSaveButton.interactable = false;
            return;
        }

        ResetGameOverCanvas();
        SaveManager.Instance.LoadGameAndChangeScene(saveFile);
    }

    public void ReturnToMenu()
    {
        if (SceneChanger.Instance != null)
        {
            ResetGameOverCanvas();
            SceneChanger.Instance.LoadSceneByIndex(0);
        }
        else
        {
            continueButton.interactable = false;
            menuButton.interactable = false;
            Debug.LogError("GameOver: Scene Changer Instance not found.");
        }
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR
            EditorApplication.isPlaying = false; // stops Play mode
        #else
            Application.Quit(); // closes the game build
        #endif
    }

    void ResetGameOverCanvas()
    {
        gameOverPanel.color = new Color(gameOverPanel.color.r, gameOverPanel.color.g, gameOverPanel.color.b, 0f);
        content.alpha = 0f;
        gameOverPanel.gameObject.SetActive(false);
        content.gameObject.SetActive(false);
    }

    public void SetNewRespawnPoint(string id)
    {
        respawnPointScene = SceneManager.GetActiveScene().buildIndex;
        respawnPointId = id;
    }

    public void SetNewRespawnPoint(int scene, string id)
    {
        respawnPointScene = scene;
        respawnPointId = id;
    }

    public void SetNewRespawnPoint(RespawnData respawnData)
    {
        respawnPointScene = respawnData.respawnSceneIndex;
        respawnPointId = respawnData.respawnLocationId;
    }

    public RespawnData GetRespawnData()
    {
        return new RespawnData
        {
            respawnSceneIndex = respawnPointScene,
            respawnLocationId = respawnPointId
        };
    }
}
