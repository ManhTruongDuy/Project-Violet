using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Default SFX")]
    public AudioClip clickSound;
    public AudioClip hoverSound;

    public bool isMusicMuted = false;
    public bool isSfxMuted = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ToggleMusic()
    {
        isMusicMuted = !isMusicMuted;
        musicSource.mute = isMusicMuted;
    }

    public void ToggleSFX()
    {
        isSfxMuted = !isSfxMuted;
        sfxSource.mute = isSfxMuted;
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;

        // Don't restart if it's the same song
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.mute = isMusicMuted;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || isSfxMuted) return;
        sfxSource.PlayOneShot(clip);
    }

    public void PlayClick()
    {
        PlaySFX(clickSound);
    }

    public void PlayHover()
    {
        PlaySFX(hoverSound);
    }
}
