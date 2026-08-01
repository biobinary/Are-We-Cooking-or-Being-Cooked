using UnityEngine;

public class SoundEffectManager : MonoBehaviour {

    public static SoundEffectManager Instance { get; private set; } = null;

    [Header("Config")]
    [SerializeField] private SoundLibrary m_library;
    [SerializeField] private int m_poolSize = 10;

    private AudioSource[] m_pool;
    private int m_poolIndex;

    private bool m_sfxEnabled = true;
    public bool IsSFXEnabled => m_sfxEnabled;

    private void Awake() {
        
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        BuildPool();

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

    public void Play(string id, bool forcedPlay = false) {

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

        src.Play();

    }

    public void PlayAt(string id, Vector3 position) {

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

        src.Play();

    }

    bool IsValidEntry(SoundLibrary.SoundEntry entry) => 
        entry != null && entry.clips != null && entry.clips.Length > 0;

    void Configure(AudioSource src, SoundLibrary.SoundEntry entry, Vector3? position) {

        float sfxVolumeFactor = SettingsManager.Instance.GetSFXVolume();
        float sfxVolume = Mathf.Lerp(0.0f, entry.volume, sfxVolumeFactor);

        src.clip = entry.clips[Random.Range(0, entry.clips.Length)];
        src.volume = entry.volume * sfxVolume;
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

    private void OnDestroy() {

        if (Instance == this)
            Instance = null;

    }

}