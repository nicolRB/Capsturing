using UnityEngine;
using UnityEngine.UI;


#if UNITY_EDITOR
using UnityEditor;
#endif

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button continueButton;

    private void OnEnable()
    {
        if (GameFlowManager.Instance != null)
            GameFlowManager.Instance.SetState(GameStateType.MainMenu);
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (continueButton == null)
        {
            Debug.LogError("MainMenu: Continue button reference is not assigned.", this);
            return;
        }

        continueButton.interactable = SaveManager.Instance != null
            && SaveManager.Instance.GetMostRecentSaveFile() != null;
    }

    public void NewGame()
    {
        if (SaveManager.Instance != null)
            SaveManager.Instance.BeginNewGame();

        if (RunicSpawnCoordinator.Instance != null)
            RunicSpawnCoordinator.Instance.ResetSpawnCounts();

        if (WorldTimer.Instance != null)
            WorldTimer.Instance.ResetForNewGame();

        if (RunicStorageManager.Instance != null)
            RunicStorageManager.Instance.ClearAllRunics();

        GameObject[] userObjects = GameObject.FindGameObjectsWithTag("User");
        foreach (GameObject user in userObjects)
        {
            Destroy(user);
        }

        if (EventDirector.Instance != null)
        {
            EventDirector.Instance.ResetAllEventCounts();
        }
        else
        {
            Debug.LogWarning("MainMenu: SaveManager instance not found. Event counts will not be reset.");
        }

        LoadScene(4);
    }

    public void ContinueGame()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("MainMenu: SaveManager instance not found.", this);
            return;
        }

        string saveFile = SaveManager.Instance.GetMostRecentSaveFile();
        if (string.IsNullOrEmpty(saveFile))
        {
            continueButton.interactable = false;
            Debug.LogWarning("MainMenu: No save file is available to continue.");
            return;
        }

        SaveManager.Instance.LoadGameAndChangeScene(saveFile);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
            EditorApplication.isPlaying = false; // stops Play mode
        #else
            Application.Quit(); // closes the game build
        #endif
    }

    public void LoadScene(int sceneIndex)
    {
        if (SceneChanger.Instance != null)
        {
            SceneChanger.Instance.LoadSceneByIndex(sceneIndex);
        }
        else
        {
            Debug.LogError("MainMenu: Scene Changer Instance not found.");
        }
    }
}