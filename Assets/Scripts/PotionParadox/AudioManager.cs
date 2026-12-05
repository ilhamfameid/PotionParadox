using System.Collections.Generic;
using UnityEngine;

// Jenis efek suara yang tersedia di game.
public enum Sfx
{
    Click,
    Pickup,
    PickupFail,
    Brew,
    BrewFail,
    DeliverOk,
    DeliverWrong,
    Rewind,
    Footstep,
    TimerTick,
    LevelStart
}

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    // Satu jenis efek suara; boleh punya beberapa klip (dipilih acak) dan variasi pitch.
    [System.Serializable]
    public class SfxEntry
    {
        public Sfx type;
        public AudioClip[] clips;
        [Range(0f, 1f)] public float volume = 1f;
        public Vector2 pitchRange = new Vector2(0.95f, 1.05f);
    }

    [Header("Musik")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip mainMenuMusic;
    [SerializeField] private AudioClip gameLoopMusic;
    [SerializeField] private AudioClip victoryMusic;
    [Tooltip("Dipakai saat semua level selesai (layar TAMAT). Jika kosong, memakai musik menang biasa.")]
    [SerializeField] private AudioClip finalVictoryMusic;
    [SerializeField] private AudioClip defeatMusic;

    [Header("Suara latar (loop)")]
    [SerializeField] private AudioClip ambientClip;

    [Header("Efek suara")]
    [SerializeField] private SfxEntry[] sfx = new SfxEntry[0];

    [Header("Volume")]
    [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.7f;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 1f;
    [Range(0f, 1f)] [SerializeField] private float ambientVolume = 0.35f;

    private AudioSource sfxSource;
    private AudioSource ambientSource;
    private readonly Dictionary<Sfx, SfxEntry> lookup = new Dictionary<Sfx, SfxEntry>();
    private readonly HashSet<string> warned = new HashSet<string>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (musicSource == null) musicSource = GetComponent<AudioSource>();
        musicSource.playOnAwake = false;

        sfxSource = CreateSource("SfxSource", false);
        ambientSource = CreateSource("AmbientSource", true);

        lookup.Clear();
        foreach (SfxEntry entry in sfx)
        {
            if (entry != null) lookup[entry.type] = entry;
        }
    }

    private void Start()
    {
        PlayAmbient();
    }

    private void Update()
    {
        // Tombol M: bisukan atau nyalakan semua suara (berguna saat demo).
        if (Input.GetKeyDown(KeyCode.M))
            AudioListener.volume = AudioListener.volume > 0.5f ? 0f : 1f;
    }

    private AudioSource CreateSource(string sourceName, bool loop)
    {
        GameObject go = new GameObject(sourceName);
        go.transform.SetParent(transform, false);
        AudioSource source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        return source;
    }

    public void PlayMenu() => PlayTrack(mainMenuMusic, true, "musik menu");
    public void PlayGameplay() => PlayTrack(gameLoopMusic, true, "musik gameplay");
    public void PlayVictory() => PlayTrack(victoryMusic, false, "musik menang");
    public void PlayFinalVictory() => PlayTrack(finalVictoryMusic != null ? finalVictoryMusic : victoryMusic, false, "musik tamat");
    public void PlayDefeat() => PlayTrack(defeatMusic, false, "musik kalah");

    private void PlayTrack(AudioClip clip, bool loop, string label)
    {
        if (musicSource == null) return;

        if (clip == null)
        {
            WarnOnce("AudioManager: " + label + " belum dipasang di Inspector.");
            return;
        }

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.volume = musicVolume;
        musicSource.Play();
    }

    private void PlayAmbient()
    {
        if (ambientSource == null || ambientClip == null) return;

        ambientSource.clip = ambientClip;
        ambientSource.volume = ambientVolume;
        ambientSource.Play();
    }

    public void PlaySfx(Sfx type)
    {
        SfxEntry entry;
        if (sfxSource == null || !lookup.TryGetValue(type, out entry) || entry.clips == null || entry.clips.Length == 0)
        {
            WarnOnce("AudioManager: efek suara " + type + " belum dipasang.");
            return;
        }

        AudioClip clip = entry.clips[Random.Range(0, entry.clips.Length)];
        if (clip == null) return;

        sfxSource.pitch = Random.Range(entry.pitchRange.x, entry.pitchRange.y);
        sfxSource.PlayOneShot(clip, entry.volume * sfxVolume);
    }

    private void WarnOnce(string message)
    {
        if (warned.Add(message)) Debug.LogWarning(message);
    }
}
