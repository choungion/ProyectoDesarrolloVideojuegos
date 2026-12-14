

using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Fuentes de audio")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Música")]
    public AudioClip bossMusic;

    [Header("Efectos de sonido")]
    public AudioClip magicSound;
    public AudioClip hitSound;
    public AudioClip bossDeathSound;
    public AudioClip victorySound;

    [Header("Volumen")]
    [Range(0f, 1f)]
    public float musicVolume = 0.5f;

    [Range(0f, 1f)]
    public float sfxVolume = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }

        musicSource.loop = true;
        musicSource.playOnAwake = false;

        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
    }

    private void Start()
    {
        PlayBossMusic();
    }

    public void PlayBossMusic()
    {
        if (bossMusic == null || musicSource == null)
            return;

        musicSource.clip = bossMusic;
        musicSource.volume = musicVolume;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayMagic()
    {
        PlaySound(magicSound);
    }

    public void PlayHit()
    {
        PlaySound(hitSound);
    }

    public void PlayBossDeath()
    {
        PlaySound(bossDeathSound);
    }

    public void PlayVictory()
    {
        PlaySound(victorySound);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.volume = sfxVolume;
        sfxSource.PlayOneShot(clip);
    }

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }
}
