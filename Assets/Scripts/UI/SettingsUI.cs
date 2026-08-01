using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour {
    
    [Header("UI")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle dyslexiaToggle;
    [SerializeField] private bool pauseGameWhenOpen = true;

    [Header("Dyslexia Toggle Visual")]
    [SerializeField] private RectTransform toggleHandle;
    [SerializeField] private float handleOffX = -130f;
    [SerializeField] private float handleOnX = 15f;
    [SerializeField] private float toggleAnimationDuration = 0.15f;

    private SettingsManager settingsManager;
    private Coroutine toggleAnimation;

    private void OnEnable() {
        ConnectUIComponents();
        ConnectSettingsManager();
        SyncUIComponents();
    }

    private void Start() {

        ConnectSettingsManager();
        SyncUIComponents();

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

    }

    private void OnDisable() {
        
        DisconnectUIComponents();
        DisconnectSettingsManager();

        if (toggleAnimation != null) {
            StopCoroutine(toggleAnimation);
            toggleAnimation = null;
        }

    }

    public void OpenSettings() {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);

        if (pauseGameWhenOpen)
            Time.timeScale = 0f;
    }

    public void CloseSettings() {
        
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pauseGameWhenOpen)
            Time.timeScale = 1f;
    
    }

    private void ConnectUIComponents() {
        
        if (musicSlider != null)
            musicSlider.onValueChanged.AddListener(SetMusicVolume);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.AddListener(SetSfxVolume);

        if (dyslexiaToggle != null)
            dyslexiaToggle.onValueChanged.AddListener(SetDyslexiaMode);

    }

    private void DisconnectUIComponents() {
        
        if (musicSlider != null)
            musicSlider.onValueChanged.RemoveListener(SetMusicVolume);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.RemoveListener(SetSfxVolume);

        if (dyslexiaToggle != null)
            dyslexiaToggle.onValueChanged.RemoveListener(SetDyslexiaMode);
    
    }

    private void ConnectSettingsManager() {
        
        SettingsManager currentManager = SettingsManager.Instance;

        if (settingsManager == currentManager)
            return;

        DisconnectSettingsManager();
        settingsManager = currentManager;

        if (settingsManager == null)
            return;

        settingsManager.MusicVolumeChanged += HandleMusicVolumeChanged;
        settingsManager.SfxVolumeChanged += HandleSfxVolumeChanged;
        settingsManager.DyslexiaModeChanged += HandleDyslexiaModeChanged;
    
    }

    private void DisconnectSettingsManager() {
        
        if (settingsManager == null)
            return;

        settingsManager.MusicVolumeChanged -= HandleMusicVolumeChanged;
        settingsManager.SfxVolumeChanged -= HandleSfxVolumeChanged;
        settingsManager.DyslexiaModeChanged -= HandleDyslexiaModeChanged;
        settingsManager = null;
    
    }

    private void SyncUIComponents() {
        
        if (settingsManager == null)
            return;

        HandleMusicVolumeChanged(settingsManager.GetMusicVolume());
        HandleSfxVolumeChanged(settingsManager.GetSFXVolume());
        HandleDyslexiaModeChanged(settingsManager.IsDyslexiaEnabled(), false);
    
    }

    private void SetMusicVolume(float volume) {
        ConnectSettingsManager();
        settingsManager?.SetMusicVolume(volume);
    }

    private void SetSfxVolume(float volume) {
        ConnectSettingsManager();
        settingsManager?.SetSFXVolume(volume);
    }

    private void SetDyslexiaMode(bool enabled) {
        ConnectSettingsManager();
        settingsManager?.ToggleDyslexia(enabled);
    }

    private void HandleMusicVolumeChanged(float volume) {
        if (musicSlider != null)
            musicSlider.SetValueWithoutNotify(volume);
    }

    private void HandleSfxVolumeChanged(float volume) {
        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(volume);
    }

    private void HandleDyslexiaModeChanged(bool enabled) {
        HandleDyslexiaModeChanged(enabled, true);
    }

    private void HandleDyslexiaModeChanged(bool enabled, bool animateToggle) {
        
        if (dyslexiaToggle != null)
            dyslexiaToggle.SetIsOnWithoutNotify(enabled);

        UpdateToggleVisual(enabled, animateToggle);
    
    }

    private void UpdateToggleVisual(bool enabled, bool animate) {
        
        if (toggleHandle == null)
            return;

        if (toggleAnimation != null)
            StopCoroutine(toggleAnimation);

        float targetX = enabled ? handleOnX : handleOffX;

        if (!animate || toggleAnimationDuration <= 0f) {
            SetToggleHandleX(targetX);
            toggleAnimation = null;
            return;
        }

        toggleAnimation = StartCoroutine(AnimateToggle(targetX));
    
    }

    private IEnumerator AnimateToggle(float targetX) {
        
        Vector2 start = toggleHandle.anchoredPosition;
        Vector2 target = new Vector2(targetX, start.y);
        float elapsed = 0f;

        while (elapsed < toggleAnimationDuration) {
            elapsed += Time.unscaledDeltaTime;
            toggleHandle.anchoredPosition = Vector2.Lerp(
                start,
                target,
                elapsed / toggleAnimationDuration);
            yield return null;
        }

        toggleHandle.anchoredPosition = target;
        toggleAnimation = null;
    
    }

    private void SetToggleHandleX(float targetX) {
        Vector2 position = toggleHandle.anchoredPosition;
        position.x = targetX;
        toggleHandle.anchoredPosition = position;
    }

}
