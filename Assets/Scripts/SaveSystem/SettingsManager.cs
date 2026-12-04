using System;
using UnityEngine;

[Serializable]
public struct GameSettings : IEquatable<GameSettings>
{
    public int cameraSensitivity;
    public int fov;
    public int masterVolume;
    public int musicVolume;
    public int sfxVolume;
    public int voiceVolume;
    public float hudScale;
    public int hudOpacity;

    public static GameSettings Default => new GameSettings
    {
        cameraSensitivity = 15,
        fov = 60,
        masterVolume = 100,
        musicVolume = 100,
        sfxVolume = 100,
        voiceVolume = 100,
        hudScale = 1f,
        hudOpacity = 100
    };

    public bool Equals(GameSettings o) =>
        cameraSensitivity == o.cameraSensitivity && fov == o.fov &&
        masterVolume == o.masterVolume && musicVolume == o.musicVolume &&
        sfxVolume == o.sfxVolume && voiceVolume == o.voiceVolume &&
        hudScale == o.hudScale && hudOpacity == o.hudOpacity;
}

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }
    const string K_MOUSE = "Settings.CameraSensitivity";
    const string K_FOV   = "Settings.FOV";
    const string K_VOLUME = "Settings.MasterVolume";
    const string K_MUSIC = "Settings.MusicVolume";
    const string K_SFX = "Settings.SFXVolume";
    const string K_VOICE = "Settings.VoiceVolume";
    const string K_HUDSCALE = "Settings.HUDScale";
    const string K_HUDOPACITY = "Settings.HUDOpacity";

    static GameSettings _current;
    static bool _loaded;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public static event Action<GameSettings> OnSettingsChanged;

    public static GameSettings Current
    {
        get
        {
            if (!_loaded) Load();
            return _current;
        }
    }

    public static float SfxVolumeMultiplier =>
        Mathf.Clamp(Current.sfxVolume, 0, 100) / 100f;

    public static float ScaleSfxVolume(float volume) =>
        volume * SfxVolumeMultiplier;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        _loaded = false;
        OnSettingsChanged = null;
    }

    public static GameSettings Load()
    {
        var d = GameSettings.Default;
        GameSettings settings = new GameSettings
        {
            cameraSensitivity = PlayerPrefs.GetInt(K_MOUSE, d.cameraSensitivity),
            fov              = PlayerPrefs.GetInt(K_FOV, d.fov),
            masterVolume     = PlayerPrefs.GetInt(K_VOLUME, d.masterVolume),
            musicVolume     = PlayerPrefs.GetInt(K_MUSIC, d.musicVolume),
            sfxVolume     = PlayerPrefs.GetInt(K_SFX, d.sfxVolume),
            voiceVolume     = PlayerPrefs.GetInt(K_VOICE, d.voiceVolume),
            hudScale         = PlayerPrefs.GetFloat(K_HUDSCALE, d.hudScale),
            hudOpacity       = PlayerPrefs.GetInt(K_HUDOPACITY, d.hudOpacity)
        };

        Apply(settings);
        return Current;
    }

    public static void Apply(GameSettings settings)
    {
        settings.masterVolume = Mathf.Clamp(settings.masterVolume, 0, 100);
        settings.musicVolume = Mathf.Clamp(settings.musicVolume, 0, 100);
        settings.sfxVolume = Mathf.Clamp(settings.sfxVolume, 0, 100);
        settings.voiceVolume = Mathf.Clamp(settings.voiceVolume, 0, 100);

        _current = settings;
        _loaded = true;
        AudioListener.volume = settings.masterVolume / 100f;
        OnSettingsChanged?.Invoke(settings);
    }

    public static void Save(GameSettings s)
    {
        Apply(s);
        s = Current;
        PlayerPrefs.SetInt(K_MOUSE, s.cameraSensitivity);
        PlayerPrefs.SetInt(K_FOV, s.fov);
        PlayerPrefs.SetInt(K_VOLUME, s.masterVolume);
        PlayerPrefs.SetInt(K_MUSIC, s.musicVolume);
        PlayerPrefs.SetInt(K_SFX, s.sfxVolume);
        PlayerPrefs.SetInt(K_VOICE, s.voiceVolume);
        PlayerPrefs.SetFloat(K_HUDSCALE, s.hudScale);
        PlayerPrefs.SetInt(K_HUDOPACITY, s.hudOpacity);
        PlayerPrefs.Save();
    }
}