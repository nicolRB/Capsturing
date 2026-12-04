using UnityEngine;
using UnityEngine.SceneManagement;


[System.Serializable]
public class SceneMusic
{
    public string sceneName;
    public AudioClip music;
}

public class SoundtrackPlayer : MonoBehaviour
{
    public static SoundtrackPlayer Instance { get; private set; }
    [SerializeField] private SceneMusic[] sceneMusic;
    private AudioSource audioSource;
    private float baseVolume = 1f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"SoundtrackPlayer duplicated in '{name}'. Keeping '{Instance.name}'.", this);
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            Debug.LogWarning("No AudioSource component found on SoundtrackPlayer.", this);
        else
            baseVolume = audioSource.volume;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SettingsManager.OnSettingsChanged += ApplySettings;
        ApplySettings(SettingsManager.Current);
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SettingsManager.OnSettingsChanged -= ApplySettings;
    }

    private void ApplySettings(GameSettings settings)
    {
        if (audioSource != null)
            audioSource.volume = baseVolume * Mathf.Clamp01(settings.musicVolume / 100f);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    public AudioClip GetMusicForScene(string sceneName)
    {
        foreach (var sceneMusicEntry in sceneMusic)
        {
            if (sceneMusicEntry.sceneName == sceneName)
            {
                return sceneMusicEntry.music;
            }
        }
        return null; // Return null if no matching scene is found
    }

    public void PlayMusicForScene(string sceneName)
    {
        AudioClip musicToPlay = GetMusicForScene(sceneName);
        if (musicToPlay != null)
        {
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource != null)
            {
                audioSource.clip = musicToPlay;
                audioSource.Play();
            }
            else
            {
                Debug.LogWarning("No AudioSource component found on SoundtrackPlayer.");
            }
        }
        else
        {
            Debug.LogWarning($"No music found for scene '{sceneName}'.");
        }
    }

    public void StopMusic()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }

    public void SetVolume(float volume)
    {
        if (audioSource != null)
        {
            audioSource.volume = baseVolume * Mathf.Clamp01(volume);
        }
    }

    public void PlayMusic(AudioClip musicClip)
    {
        if (musicClip == null)
        {
            Debug.LogWarning("Provided music clip is null.");
            return;
        }

        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogWarning("No AudioSource component found on SoundtrackPlayer.");
            return;
        }

        if (audioSource.clip == musicClip)
        {
            if (!audioSource.isPlaying)
                audioSource.Play();

            return;
        }

        audioSource.clip = musicClip;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void PauseMusic()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Pause();
        }
    }

    public void ResumeMusic()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.UnPause();
        }
    }

    public void ResetMusic()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.clip = null;
        }
    }
}
