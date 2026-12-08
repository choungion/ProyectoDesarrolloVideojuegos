using UnityEngine;

public class StartLevelMusic : MonoBehaviour
{
    [SerializeField] private AudioClip levelMusic;
    [SerializeField] [Range(0f, 1f)] private float musicVolume = 0.3f;

    private void OnEnable()
    {
        if (MusicFader.Instance != null && levelMusic != null)
        {
            MusicFader.Instance.PlayMusicWithFade(levelMusic, musicVolume);
        }
    }
}