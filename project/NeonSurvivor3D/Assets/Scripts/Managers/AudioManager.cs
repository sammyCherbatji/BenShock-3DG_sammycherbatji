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

    [Header("Sound Effects")]
    public AudioSource sfxSource;
    public AudioClip playerShoot;
    public AudioClip enemyExplosion;
    public AudioClip bossShoot;
    public AudioClip bossShockwave;
    public AudioClip bossDefeat;
    public AudioClip buttonClick;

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
        float targetVolume = musicSource.volume;

        while (musicSource.isPlaying && musicSource.volume > 0.01f)
        {
            musicSource.volume = Mathf.MoveTowards(
                musicSource.volume, 0f,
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

        while (musicSource.volume < targetVolume)
        {
            musicSource.volume = Mathf.MoveTowards(
                musicSource.volume, targetVolume,
                targetVolume * Time.unscaledDeltaTime / fadeDuration
            );
            yield return null;
        }

        musicSource.volume = targetVolume;
        musicTransition = null;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip);
    }
}