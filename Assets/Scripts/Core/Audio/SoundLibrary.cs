using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundLibrary", menuName = "Audio/Sound Library")]
public class SoundLibrary : ScriptableObject {

    [System.Serializable]
    public class SoundEntry {
    
        [Header("General")]
        public string id;
        public AudioClip[] clips;

        [Header("Configs")]
        [Range(0f, 1f)] public float volume = 1f;
        [Range(-3f, 3f)] public float pitchMin = 1f;
        [Range(-3f, 3f)] public float pitchMax = 1f;
        public bool spatial = false;
        [Range(1f, 500f)] public float maxDistance = 20f;
    
    }

    [Header("Sound Entries")]
    [SerializeField] private List<SoundEntry> m_sounds = new();
    public IReadOnlyList<SoundEntry> sounds => m_sounds.AsReadOnly();

    private Dictionary<string, SoundEntry> m_soundMap;

    public SoundEntry Get(string id) {
        CreateSoundEntryMap();
        m_soundMap.TryGetValue(id, out var entry);
        return entry;
    }

    public void Add(SoundEntry entry) {
        
        CreateSoundEntryMap();

        if (sounds == null)
            return;

        if (m_soundMap.TryGetValue(entry.id, out var sound))
            return;

        m_sounds.Add(entry);
        m_soundMap[entry.id] = entry;

    }

    private void CreateSoundEntryMap() {

        if (m_soundMap != null)
            return;

        m_soundMap = new();

        if (sounds == null)
            return;

        foreach (SoundEntry s in sounds) {

            if (s == null || string.IsNullOrWhiteSpace(s.id))
                continue;

            m_soundMap[s.id] = s;

        }

    }

}