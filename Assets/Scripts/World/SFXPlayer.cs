using UnityEngine;

public class SFXPlayer : MonoBehaviour 
{
    public static SFXPlayer Instance { get; private set; }

    private AudioSource audioSource;
    void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogWarning($"SFXPlayer duplicated in '{name}'. Keeping '{Instance.name}'.", this);
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) {
            Debug.LogWarning("SFXPlayer: No AudioSource component found on the GameObject. Please add one.", this);
        }
    }

    public void PlaySFX(AudioClip clip, Vector3 position, float volume = 1f) {
        if (clip != null) {
            AudioSource.PlayClipAtPoint(clip, position, SettingsManager.ScaleSfxVolume(volume));
        } else {
            Debug.LogWarning("SFXPlayer: Attempted to play a null AudioClip.");
        }
    }

    public void Play2DSFX(AudioClip clip, float volume = 1f) {
        if (clip == null) {
            Debug.LogWarning("SFXPlayer: Attempted to play a null AudioClip.");
            return;
        }

        if (audioSource == null) {
            Debug.LogError("SFXPlayer: Cannot play 2D SFX without an AudioSource.", this);
            return;
        }

        audioSource.PlayOneShot(clip, SettingsManager.ScaleSfxVolume(volume));
    }
}