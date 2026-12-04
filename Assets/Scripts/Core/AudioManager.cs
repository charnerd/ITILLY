using UnityEngine;

// Put ONE of these in the MainMenu scene with two AudioSources (music + sfx).
// It survives scene loads. Every call is null-safe, so levels still run if you
// press Play on them directly without an AudioManager.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;

    private const string MuteKey = "AudioMuted";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (musicSource != null)
        {
            musicSource.loop = true;
            musicSource.volume = musicVolume;
        }
        if (sfxSource != null) sfxSource.volume = sfxVolume;

        AudioListener.volume = IsMuted() ? 0f : 1f;
    }

    public static void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (Instance == null || clip == null || Instance.sfxSource == null) return;
        Instance.sfxSource.PlayOneShot(clip, volumeScale);
    }

    public static void PlayMusic(AudioClip clip)
    {
        if (Instance == null || clip == null || Instance.musicSource == null) return;
        if (Instance.musicSource.clip == clip && Instance.musicSource.isPlaying) return;

        Instance.musicSource.clip = clip;
        Instance.musicSource.Play();
    }

    public static void StopMusic()
    {
        if (Instance == null || Instance.musicSource == null) return;
        Instance.musicSource.Stop();
    }

    // Hook this to a mute button (or keep using AudioToggle from AOL-HD).
    public void ToggleMute()
    {
        bool muted = !IsMuted();
        PlayerPrefs.SetInt(MuteKey, muted ? 1 : 0);
        PlayerPrefs.Save();
        AudioListener.volume = muted ? 0f : 1f;
    }

    public static bool IsMuted()
    {
        return PlayerPrefs.GetInt(MuteKey, 0) == 1;
    }
}
