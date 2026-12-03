using UnityEngine;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Music")]
    public AudioSource musicSource;
    public AudioClip mainMenuMusic;
    public AudioClip gameplayMusic;
    public AudioClip bossMusic;

    [Range(0f, 1f)]
    public float musicVolume = 0.35f;

    [Header("Sound Effects")]
    public AudioSource sfxSource;
    public AudioClip playerShoot;
    public AudioClip enemyExplosion;
    public AudioClip bossShoot;
    public AudioClip bossShockwave;
    public AudioClip bossDefeat;
    public AudioClip buttonClick;

    [Range(0f, 1f)]
    public float sfxVolume = 1f;

    [Header("Fade Settings")]
    public float fadeDuration = 1.5f;

    private Coroutine musicTransition;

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
            return;
        }

        ApplyMusicVolume();
        ApplySFXVolume();
    }

    public void PlayMusic(AudioClip music)
    {
        if (music == null || musicSource == null)
            return;

        if (musicSource.clip == music && musicSource.isPlaying)
            return;

        if (musicTransition != null)
            StopCoroutine(musicTransition);

        musicTransition = StartCoroutine(FadeToMusic(music));
    }

    private IEnumerator FadeToMusic(AudioClip newMusic)
    {
        float targetVolume = musicVolume;

        while (musicSource.isPlaying && musicSource.volume > 0.01f)
        {
            musicSource.volume = Mathf.MoveTowards(
                musicSource.volume,
                0f,
                targetVolume * Time.unscaledDeltaTime / fadeDuration
            );

            yield return null;
        }

        musicSource.Stop();
        musicSource.clip = newMusic;
        musicSource.loop = true;
        musicSource.pitch = 1f;
        musicSource.volume = 0f;
        musicSource.Play();

        while (musicSource.volume < musicVolume)
        {
            musicSource.volume = Mathf.MoveTowards(
                musicSource.volume,
                musicVolume,
                targetVolume * Time.unscaledDeltaTime / fadeDuration
            );

            yield return null;
        }

        musicSource.volume = musicVolume;
        musicTransition = null;
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        ApplyMusicVolume();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        ApplySFXVolume();
    }

    private void ApplyMusicVolume()
    {
        if (musicSource != null && musicTransition == null)
            musicSource.volume = musicVolume;
    }

    private void ApplySFXVolume()
    {
        if (sfxSource != null)
            sfxSource.volume = sfxVolume;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip);
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClick);
    }
}