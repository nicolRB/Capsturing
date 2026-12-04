using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuManager : MonoBehaviour
{
    [Header("Menus")]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject saveLoadMenu;
    [SerializeField] private GameObject runicStorageMenu;
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private GameObject runicInspectionMenu;
    [SerializeField] private Vector2 popupTextOffset = new Vector2(0, 0);
    [SerializeField] private Color popupTextColor = new Color(0.24f, 0.24f, 0.24f);
    private GameObject currentMenu;
    private readonly List<GameObject> previousMenus = new List<GameObject>();

    public GameObject CurrentMenu => currentMenu;

    [Header("Other References")]
    [SerializeField] private GameObject popupTextPrefab; 
    [SerializeField] private Canvas canvas;

    [Header("Menu State")]
    [Tooltip("Enables pause and gameplay menus while the player is in the game.")]
    [SerializeField] private bool onGame = true;

    // Propriedade para checar se o jogo está pausado via GameFlowManager (exemplo de acesso)
    public bool IsPaused => GameFlowManager.Instance != null && GameFlowManager.Instance.IsGamePaused;

    void Start()
    {
        if (canvas == null) canvas = gameObject.GetComponent<Canvas>();
        if (pauseMenu == null) pauseMenu = GameObject.Find("PauseMenu");

        Resume();

        if (saveLoadMenu != null) saveLoadMenu.SetActive(false);
        if (runicStorageMenu != null) runicStorageMenu.SetActive(false);
        if (runicInspectionMenu != null) runicInspectionMenu.SetActive(false);
        if (settingsMenu != null) settingsMenu.SetActive(false);
    }

    void Update()
    {
        // Se o jogo estiver bloqueado por outro sistema (ex: cutscene de câmera ou tutorial rodando), o menu não deve abrir pelo ESC
        bool canToggleMenu = GameFlowManager.Instance == null || GameFlowManager.Instance.CanOpenMenu;

        if (Keyboard.current.escapeKey.wasReleasedThisFrame && onGame && canToggleMenu) Escape();
        
        if (Keyboard.current.tabKey.wasPressedThisFrame && onGame && !IsPaused && canToggleMenu
        && currentMenu != runicStorageMenu) 
            Open(runicStorageMenu);
        else if (Keyboard.current.tabKey.wasPressedThisFrame && currentMenu == runicStorageMenu) 
            Escape();
    }

    public void Open(GameObject menu)
    {
        if (currentMenu != null)
        {
            previousMenus.Add(currentMenu);
            currentMenu.SetActive(false);
        }
        currentMenu = menu;
        currentMenu.SetActive(true);

        if (PlayerController.Instance != null && PlayerController.Instance.HUD != null)
        {
            PlayerController.Instance.HUD.InstantHideHud(true);
        }
    }

    public void Escape()
    {
        if (!IsPaused && currentMenu == null) 
        {
            Pause(); 
        }
        else if (currentMenu == pauseMenu) 
        {
            Resume();
        }
        else if (previousMenus.Count > 0)
        {
            currentMenu.SetActive(false);
            int lastIndex = previousMenus.Count - 1;
            currentMenu = previousMenus[lastIndex];
            previousMenus.RemoveAt(lastIndex);
            currentMenu.SetActive(true);
        }
        else
        {
            currentMenu.SetActive(false);
            currentMenu = null;

            if (!IsPaused && PlayerController.Instance != null && PlayerController.Instance.HUD != null)
            {
                PlayerController.Instance.HUD.InstantHideHud(false);
            }
        }
    }

    public void OpenSaveLoadMenu() => Open(saveLoadMenu);
    public void OpenSettingsMenu() => Open(settingsMenu);
    public void OpenRunicStorageMenu() => Open(runicStorageMenu);
    public void OpenRunicInspectionMenu(RunicSaveData data)
    {
        Open(runicInspectionMenu);
        RunicInspectionMenu inspectionMenu = runicInspectionMenu.GetComponent<RunicInspectionMenu>();
        inspectionMenu.SetupPage(data);
    }

    public void Pause()
    {
        // Notifica o gerenciador global que o jogo foi pausado por menu
        if (GameFlowManager.Instance != null)
        {
            GameFlowManager.Instance.SetState(GameStateType.PausedByMenu);
        }

        currentMenu = pauseMenu;

        if (PlayerController.Instance != null && PlayerController.Instance.HUD != null)
            PlayerController.Instance.HUD.InstantHideHud(true);

        if (pauseMenu != null)
            pauseMenu.SetActive(true);
    }

    public void Resume()
    {
        // Notifica o gerenciador global que o jogo voltou ao estado normal de gameplay
        if (GameFlowManager.Instance != null)
        {
            GameFlowManager.Instance.SetState(GameStateType.Playing);
        }

        currentMenu = null;

        if (pauseMenu != null) pauseMenu.SetActive(false);

        if (PlayerController.Instance != null && PlayerController.Instance.HUD != null && PlayerController.Instance.CastingState != CastState.Channeling)
            PlayerController.Instance.HUD.InstantHideHud(false);
        
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void CloseAllMenus()
    {
        if (currentMenu != null)
        {
            currentMenu.SetActive(false);
            currentMenu = null;
        }
        previousMenus.Clear();
        Resume(); 
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
            EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    public SaveDataContainer GetCurrentGameData()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager instance is null. Cannot get current game data.");
            return null;
        }

        SaveDataContainer data = new SaveDataContainer();

        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.PopulateSaveData(data);
        }

        if (RunicStorageManager.Instance != null)
        {
            RunicStorageManager.Instance.PopulateSaveData(data);
        }

        if (EventDirector.Instance != null)
        {
            data.eventCounts = EventDirector.Instance.GetSaveData();
        }

        if (GameOver.Instance != null)
        {
            data.respawnData = GameOver.Instance.GetRespawnData();
        }

        if (WorldTimer.Instance != null)
        {
            data.savePlayTime = WorldTimer.Instance.TotalPlayTime;
        }

        if (RunicSpawnCoordinator.Instance != null)
        {
            RunicSpawnCoordinator.Instance.PopulateSaveData(data);
        }

        data.sceneIndex = SceneManager.GetActiveScene().buildIndex;
        return data;
    }

    public void SaveGame()
    {
        SaveManager.Instance.SaveGame(GetCurrentGameData());
        PopupText(popupTextOffset, "Game Saved", 50, popupTextColor);
    }

    public void MainMenu()
    {
        if (EventDirector.Instance != null)
            EventDirector.Instance.LoadSaveData(null); // limpa as contagens da sessão
        SceneChanger.Instance.LoadSceneByIndex(0);
    }

    public void PopupText(Vector2 coordinates, string text, float fontSize, Color color)
    {
        if (popupTextPrefab == null)
        {
            Debug.LogError("popupTextPrefab not assigned.");
            return;    
        }

        GameObject obj = Instantiate(popupTextPrefab, canvas.transform);
        if (obj == null)
        {
            Debug.LogError("MenuManager: Failed to instantiate textPrefab.", this);
            return;
        }

        PopupText popup = obj.GetComponent<PopupText>();
        if (popup == null)
        {
            Debug.LogError("MenuManager: textPrefab does not have a PopupText component.", this);
            Destroy(obj);
            return;
        }
        
        popup.Setup(coordinates, text, fontSize, color, 0.6f, 50);
        popup.Play();
    }
}