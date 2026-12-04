using System.Linq;
using UnityEngine;

public class PlayerSFXController : MonoBehaviour
{
    [SerializeField] private AudioClip[] damageClip;
    [SerializeField] private AudioClip[] deathClip;
    [Range(0f, 1f)] public float volume = 0.8f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayDamageSFX()
    {
        int clipIndex = damageClip.Count() > 1 ? GetRandomClipIndex(damageClip) : 0;
        audioSource.PlayOneShot(damageClip[clipIndex], SettingsManager.ScaleSfxVolume(volume));
    }

    public void PlayDeathSFX()
    {
        int clipIndex = deathClip.Count() > 1 ? GetRandomClipIndex(deathClip) : 0;
        audioSource.PlayOneShot(deathClip[clipIndex], SettingsManager.ScaleSfxVolume(volume));
    }

    private int GetRandomClipIndex(AudioClip[] clips)
    {
        return Random.Range(0, clips.Length);
    }

    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
    }
}
