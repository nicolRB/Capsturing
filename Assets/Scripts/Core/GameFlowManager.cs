using UnityEngine;

public enum GameStateType
{
    MainMenu,
    Playing,
    PausedByMenu,
    PausedByCinematic,
    PausedByTutorial,
    GameOver,
    Loading
}

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }

    [Header("Current State")]
    [SerializeField] private GameStateType currentState = GameStateType.Playing;

    private bool isGamePaused;
    private bool canOpenMenu;

    public bool IsGamePaused => isGamePaused;
    public bool CanOpenMenu => canOpenMenu;
    public GameStateType CurrentState => currentState;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"GameFlowManager duplicated in '{name}'. Keeping '{Instance.name}'.", this);
            Instance.SetState(currentState);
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

    void Start()
    {
        // Ensures that the configured initial state is applied when the scene starts.
        SetState(currentState);
    }

    public void SetState(GameStateType newGameState)
    {
        currentState = newGameState;

        // Configure global flags and rules according to the current state.
        switch (currentState)
        {
            case GameStateType.Playing:
                Time.timeScale = 1f;
                isGamePaused = false;
                canOpenMenu = true;
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                break;

            case GameStateType.PausedByMenu:
                Time.timeScale = 0f;
                isGamePaused = true;
                canOpenMenu = true; // Allows you to close the menu using ESC.
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                break;

            case GameStateType.PausedByCinematic:
                Time.timeScale = 1f;
                isGamePaused = true;
                canOpenMenu = false; // Prevents opening the pause menu during a cutscene.
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                break;

            case GameStateType.PausedByTutorial:
                Time.timeScale = 0f; // Freezes the game for the tutorial pop-up.
                isGamePaused = true;
                canOpenMenu = false; // Prevents opening the pause menu on top of the tutorial.
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None; // Release the cursor to click the "Ok" button.
                break;

            case GameStateType.GameOver:
                Time.timeScale = 1f;
                isGamePaused = true;
                canOpenMenu = false;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                break;

            case GameStateType.Loading:
                Time.timeScale = 1f;
                isGamePaused = true;
                canOpenMenu = false;
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                break;

            case GameStateType.MainMenu:
                Time.timeScale = 1f;
                isGamePaused = true;
                canOpenMenu = false;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                break;
        }

        Debug.Log($"[GameFlowManager] Game state changed to: {currentState}");
    }
}
