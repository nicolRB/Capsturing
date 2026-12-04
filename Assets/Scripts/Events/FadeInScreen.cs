using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class FadeInScreen : MonoBehaviour
{
    [Header("Fade In Settings")]
    [SerializeField] private float panelFadeInStart;
    [SerializeField] private float panelFadeInTime;
    [SerializeField] private float contentFadeInStart;
    [SerializeField] private float contentFadeInTime;

    [Header("References")]
    [SerializeField] private CanvasGroup panel;
    [SerializeField] private CanvasGroup content;
    [SerializeField] private Button loadLastSaveButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button exitButton;

    private float timer;
    private float panelOpactity;
    private float contentOpacity;

    void Start()
    {
        timer = 0f;
        panelOpactity = 0f;
        contentOpacity = 0f;

        panel.alpha = panelOpactity;
        content.alpha = contentOpacity;

        StartCoroutine(FadeIn());
    }

    public IEnumerator FadeIn()
    {
        Debug.Log($"{name}: Fading In");

        while (timer < panelFadeInStart + panelFadeInTime)
        {
            timer += Time.deltaTime;

            if (timer >= panelFadeInStart)
            {
                float t = Mathf.Clamp01((timer - panelFadeInStart) / panelFadeInTime);
                panelOpactity = Mathf.Lerp(0f, 1f, t);
                panel.alpha = panelOpactity;
            }

            if (timer >= contentFadeInStart)
            {
                float t = Mathf.Clamp01((timer - contentFadeInStart) / contentFadeInTime);
                contentOpacity = Mathf.Lerp(0f, 1f, t);
                content.alpha = contentOpacity;
            }

            yield return null;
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

        SaveManager.Instance.LoadGameAndChangeScene(saveFile);
    }

    public void ReturnToMenu()
    {
        if (SceneChanger.Instance != null)
        {
            SceneChanger.Instance.LoadSceneByIndex(0);
        }
        else
        {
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
}
