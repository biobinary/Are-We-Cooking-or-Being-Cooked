using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEffectManager : MonoBehaviour {

    private class TrackerEntry {
        public Coroutine Coroutine {  get; set; }
        public float NormalVolume {  get; set; }
    }

    public static SoundEffectManager Instance { get; private set; } = null;

    [Header("Config")]
    [SerializeField] private SoundLibrary m_library;
    [SerializeField] private int m_poolSize = 10;

    private AudioSource[] m_pool;
    private int m_poolIndex;

    private bool m_sfxEnabled = true;
    public bool IsSFXEnabled => m_sfxEnabled;

    private SettingsManager settingsManager;

    private readonly Dictionary<AudioSource, TrackerEntry> m_audioSourceActivationTracker = new();

    private void Awake() {
        
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        BuildPool();

    }

    private void OnEnable() {
        ConnectSettingsManager();
    }

    private void Start() {
        ConnectSettingsManager();
    }

    private void OnDisable() {
        DisconnectSettingsManager();
        ClearAudioSourceTrackers();
    }

    void BuildPool() {

        m_pool = new AudioSource[m_poolSize];

        for (int i = 0; i < m_poolSize; i++) {

            var go = new GameObject($"SFX_{i}");
            go.transform.SetParent(transform);

            m_pool[i] = go.AddComponent<AudioSource>();
            m_pool[i].playOnAwake = false;

        }

    }

    private AudioSource GetSource() {
        var src = m_pool[m_poolIndex];
        m_poolIndex = (m_poolIndex + 1) % m_pool.Length;
        return src;
    }

    private void ConnectSettingsManager() {

        SettingsManager currentManager = SettingsManager.Instance;

        if (settingsManager == currentManager)
            return;

        DisconnectSettingsManager();
        settingsManager = currentManager;

        if (settingsManager == null)
            return;

        settingsManager.SfxVolumeChanged += HandleSfxVolumeChanged;

    }

    private void DisconnectSettingsManager() {

        if (settingsManager == null)
            return;

        settingsManager.SfxVolumeChanged -= HandleSfxVolumeChanged;
        settingsManager = null;

    }

    private void ClearAudioSourceTrackers() {

        foreach (TrackerEntry trackerEntry in m_audioSourceActivationTracker.Values) {

            if (trackerEntry?.Coroutine != null)
                StopCoroutine(trackerEntry.Coroutine);

        }

        m_audioSourceActivationTracker.Clear();

    }

    public void Play(string id, bool forcedPlay = false) {

        if (!isActiveAndEnabled)
            return;

        ConnectSettingsManager();

        if (settingsManager == null) {
            Debug.LogWarning("[Audio] Settings manager is not available");
            return;
        }

        if (!m_sfxEnabled && !forcedPlay)
            return;

        if (m_library == null) {
            Debug.LogWarning("[Audio] Sound library is not assigned");
            return;
        }

        var entry = m_library.Get(id);
        if (!IsValidEntry(entry)) {
            Debug.LogWarning($"[Audio] '{id}' not found");
            return;
        }

        var src = GetSource();
        Configure(src, entry, null);
        SetupAudioSourceTracker(src, entry);

    }

    public void PlayAt(string id, Vector3 position) {

        if (!isActiveAndEnabled)
            return;

        ConnectSettingsManager();

        if (settingsManager == null) {
            Debug.LogWarning("[Audio] Settings manager is not available");
            return;
        }

        if (!m_sfxEnabled)
            return;

        if (m_library == null) {
            Debug.LogWarning("[Audio] Sound library is not assigned");
            return;
        }

        var entry = m_library.Get(id);
        if (!IsValidEntry(entry)) {
            Debug.LogWarning($"[Audio] '{id}' not found");
            return;
        }

        var src = GetSource();
        src.transform.position = position;

        Configure(src, entry, position);
        SetupAudioSourceTracker(src, entry);

    }

    private void SetupAudioSourceTracker(AudioSource audioSource, SoundLibrary.SoundEntry soundEntry) {

        if (audioSource == null || audioSource.clip == null)
            return;

        if ( m_audioSourceActivationTracker.TryGetValue(audioSource, out TrackerEntry entry) &&
             entry != null ) {

            Coroutine entryCoroutine = entry.Coroutine;
            StopCoroutine(entryCoroutine);

        }

        TrackerEntry audioSourceTrackerEntry = new() {
            Coroutine = StartCoroutine(PlayAndWait(audioSource)),
            NormalVolume = soundEntry.volume
        };

        m_audioSourceActivationTracker[audioSource] = audioSourceTrackerEntry;

    }

    private IEnumerator PlayAndWait(AudioSource audioSource) {

        if (audioSource == null || audioSource.clip == null)
            yield break;

        audioSource.Play();
        yield return new WaitWhile(() => audioSource.isPlaying);

        m_audioSourceActivationTracker.Remove(audioSource);

    }

    bool IsValidEntry(SoundLibrary.SoundEntry entry) => 
        entry != null && entry.clips != null && entry.clips.Length > 0;

    void Configure(AudioSource src, SoundLibrary.SoundEntry entry, Vector3? position) {

        if (settingsManager == null)
            return;

        float sfxVolumeFactor = settingsManager.GetSFXVolume();
        float sfxVolume = Mathf.Lerp(0.0f, entry.volume, sfxVolumeFactor);

        src.clip = entry.clips[Random.Range(0, entry.clips.Length)];
        src.volume = sfxVolume;
        src.pitch = Random.Range(entry.pitchMin, entry.pitchMax);

        if (entry.spatial && position.HasValue) {
            src.spatialBlend = 0.7f;
            src.rolloffMode = AudioRolloffMode.Logarithmic;
            src.maxDistance = entry.maxDistance;
            src.minDistance = 6f;

        } else {
            src.spatialBlend = 0f;

        }

    }

    private void HandleSfxVolumeChanged(float newVolumeFactor) {

        Dictionary<AudioSource, TrackerEntry>.KeyCollection activeAudioSources =
            m_audioSourceActivationTracker.Keys;

        foreach (AudioSource audioSource in activeAudioSources) {

            TrackerEntry trackerEntry = m_audioSourceActivationTracker[audioSource];

            float normalVolume = trackerEntry.NormalVolume;
            float newVolume = Mathf.Lerp(0.0f, normalVolume, newVolumeFactor);

            audioSource.volume = newVolume;

        }

    }

    private void OnDestroy() {

        DisconnectSettingsManager();
        ClearAudioSourceTrackers();

        if (Instance == this)
            Instance = null;

    }

}
