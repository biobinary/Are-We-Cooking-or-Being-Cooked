using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class SettingsManager : MonoBehaviour {
    
    private const string MusicVolumeKey = "MusicVolume";
    private const string SfxVolumeKey = "SFXVolume";
    private const string DyslexiaModeKey = "DyslexiaMode";

    public static SettingsManager Instance { get; private set; }

    public event Action<float> MusicVolumeChanged;
    public event Action<float> SfxVolumeChanged;
    public event Action<bool> DyslexiaModeChanged;

    [Header("Audio")]
    [SerializeField] private AudioSource musicSource;

    [Header("Fonts")]
    [SerializeField] private TMP_FontAsset normalFont;
    [SerializeField] private TMP_FontAsset dyslexiaFont;

    private float musicVolume = 1f;
    private float sfxVolume = 1f;
    private bool dyslexiaEnabled;

    private AudioClip currentClip;
    private Coroutine fadeCoroutine;

    private void Awake() {

        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadSettings();
        ApplyMusicVolume();
    
    }

    private void OnDestroy() {
        
        if (Instance == this)
            Instance = null;

    }

    public void PlayMusic(AudioClip newClip, bool loop = true, float fadeDuration = 1f) {
        
        if (musicSource == null || newClip == null)
            return;

        if (currentClip == newClip && musicSource.isPlaying)
            return;

        currentClip = newClip;

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeToNewClip(newClip, loop, fadeDuration));
    
    }

    public void SetMusicVolume(float volume) {
        
        float clampedVolume = Mathf.Clamp01(volume);
        bool hasChanged = !Mathf.Approximately(musicVolume, clampedVolume);

        musicVolume = clampedVolume;
        ApplyMusicVolume();

        if (!hasChanged)
            return;

        PlayerPrefs.SetFloat(MusicVolumeKey, musicVolume);
        PlayerPrefs.Save();
        MusicVolumeChanged?.Invoke(musicVolume);
    
    }

    public float GetMusicVolume() {
        return musicVolume;
    }

    public void SetSFXVolume(float volume) {
        
        float clampedVolume = Mathf.Clamp01(volume);

        if (Mathf.Approximately(sfxVolume, clampedVolume))
            return;

        sfxVolume = clampedVolume;

        PlayerPrefs.SetFloat(SfxVolumeKey, sfxVolume);
        PlayerPrefs.Save();
        SfxVolumeChanged?.Invoke(sfxVolume);

    }

    public float GetSFXVolume() {
        return sfxVolume;
    }

    public void ToggleDyslexia(bool enabled) {
        
        if (dyslexiaEnabled == enabled)
            return;

        dyslexiaEnabled = enabled;

        PlayerPrefs.SetInt(DyslexiaModeKey, enabled ? 1 : 0);
        PlayerPrefs.Save();

        ApplyFontToAllText(enabled);

        DyslexiaModeChanged?.Invoke(enabled);

    }

    private void ApplyFontToAllText(bool dyslexiaEnabled) {

        TMP_FontAsset targetFont = dyslexiaEnabled ? dyslexiaFont : normalFont;

        if (targetFont == null)
            return;

        TMP_Text[] allTexts = FindObjectsOfType<TMP_Text>(true);

        foreach (TMP_Text text in allTexts)
            text.font = targetFont;

    }

    public bool IsDyslexiaEnabled() {
        return dyslexiaEnabled;
    }

    private IEnumerator FadeToNewClip(AudioClip newClip, bool loop, float duration) {
        
        float halfDuration = duration * 0.5f;

        if (halfDuration > 0f) {
            float startVolume = musicSource.volume;
            float elapsed = 0f;

            while (elapsed < halfDuration) {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / halfDuration);
                yield return null;
            }
        }

        musicSource.clip = newClip;
        musicSource.loop = loop;
        musicSource.Play();

        if (halfDuration > 0f) {
            float elapsed = 0f;

            while (elapsed < halfDuration) {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(0f, musicVolume, elapsed / halfDuration);
                yield return null;
            }
        }

        musicSource.volume = musicVolume;
        fadeCoroutine = null;

    }

    private void ApplyMusicVolume() {
        
        if (musicSource != null)
            musicSource.volume = musicVolume;

    }

    private void LoadSettings() {
        musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
        sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, 1f);
        dyslexiaEnabled = PlayerPrefs.GetInt(DyslexiaModeKey, 0) == 1;
    }

}
