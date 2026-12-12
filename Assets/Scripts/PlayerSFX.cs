using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerSFX : MonoBehaviour
{
    [Header("Pasos")]
    [SerializeField] private AudioClip[] stepClips;
    [SerializeField] [Range(0f, 1f)] private float stepVolume = 0.45f;
    [SerializeField] private float stepCooldown = 0.28f;

    [Header("Salto")]
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] [Range(0f, 1f)] private float jumpVolume = 0.65f;

    [Header("Daño")]
    [SerializeField] private AudioClip hurtClip;
    [SerializeField] [Range(0f, 1f)] private float hurtVolume = 0.75f;

    [Header("Ataque")]
    [SerializeField] private AudioClip[] attackClips;
    [SerializeField] [Range(0f, 1f)] private float attackVolume = 0.7f;

    [Header("Variación leve de tono")]
    [SerializeField] private Vector2 pitchRange = new Vector2(0.95f, 1.05f);

    private AudioSource sfxSource;
    private float nextStepTime;

    private void Awake()
    {
        sfxSource = GetComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f;
    }

    public void PlayStep()
    {
        if (stepClips == null || stepClips.Length == 0) return;
        if (Time.time < nextStepTime) return;

        nextStepTime = Time.time + stepCooldown;
        AudioClip clip = stepClips[Random.Range(0, stepClips.Length)];
        PlayOneShotWithPitch(clip, stepVolume);
    }

    public void PlayJump()
    {
        if (jumpClip == null) return;
        PlayOneShotWithPitch(jumpClip, jumpVolume);
    }

    public void PlayHurt()
    {
        if (hurtClip == null) return;
        PlayOneShotWithPitch(hurtClip, hurtVolume);
    }

    public void PlayAttack()
    {
        if (attackClips != null && attackClips.Length > 0)
        {
            AudioClip clip = attackClips[Random.Range(0, attackClips.Length)];
            PlayOneShotWithPitch(clip, attackVolume);
        }
    }

    private void PlayOneShotWithPitch(AudioClip clip, float volume)
    {
        if (clip == null) return;
        sfxSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        sfxSource.PlayOneShot(clip, volume);
    }
}