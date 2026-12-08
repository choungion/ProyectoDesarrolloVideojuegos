using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicFader : MonoBehaviour
{
    public static MusicFader Instance { get; private set; }

    [SerializeField] private float fadeDuration = 1.0f;

    private AudioSource audioSource;
    private Coroutine fadeRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.spatialBlend = 0f;
    }

    public void PlayMusicWithFade(AudioClip newClip, float targetVolume = 0.3f)
    {
        if (newClip == null) return;
        if (audioSource.clip == newClip && audioSource.isPlaying) return;

        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        fadeRoutine = StartCoroutine(FadeRoutine(newClip, targetVolume));
    }

    private IEnumerator FadeRoutine(AudioClip newClip, float targetVolume)
    {
        float startVolume = audioSource.volume;

        // Fade out de la pista actual
        if (audioSource.isPlaying && startVolume > 0.001f)
        {
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                audioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeDuration);
                yield return null;
            }
        }

        audioSource.Stop();
        audioSource.clip = newClip;
        audioSource.volume = 0f;
        audioSource.Play();

        // Fade in de la nueva pista
        float inElapsed = 0f;
        while (inElapsed < fadeDuration)
        {
            inElapsed += Time.unscaledDeltaTime;
            audioSource.volume = Mathf.Lerp(0f, targetVolume, inElapsed / fadeDuration);
            yield return null;
        }

        audioSource.volume = targetVolume;
        fadeRoutine = null;
    }
}