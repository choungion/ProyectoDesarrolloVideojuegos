using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EnemySFX : MonoBehaviour
{
    [Header("Pasos / Patrulla")]
    [SerializeField] private AudioClip[] stepClips;
    [SerializeField] [Range(0f, 1f)] private float stepVolume = 0.35f;
    [SerializeField] private float stepCooldown = 0.28f;

    [Header("Ataque")]
    [SerializeField] private AudioClip[] attackClips;
    [SerializeField] [Range(0f, 1f)] private float attackVolume = 0.65f;

    [Header("Daño / Muerte")]
    [SerializeField] private AudioClip[] hurtClips;
    [SerializeField] [Range(0f, 1f)] private float hurtVolume = 0.7f;
    [SerializeField] private AudioClip deathClip;
    [SerializeField] [Range(0f, 1f)] private float deathVolume = 0.75f;

    [Header("Audio 3D y tono")]
    [SerializeField] private Vector2 pitchRange = new Vector2(0.92f, 1.08f);
    [SerializeField] private float minDistance = 2f;
    [SerializeField] private float maxDistance = 14f;

    private AudioSource audioSource;
    private float nextStepTime;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 1f;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
    }

    public void PlayStep()
    {
        if (stepClips == null || stepClips.Length == 0) return;
        if (Time.time < nextStepTime) return;

        nextStepTime = Time.time + stepCooldown;
        PlayRandomClip(stepClips, stepVolume);
    }

    public void PlayAttack()
    {
        PlayRandomClip(attackClips, attackVolume);
    }

    public void PlayHurt()
    {
        PlayRandomClip(hurtClips, hurtVolume);
    }

    public void PlayDeath()
    {
        if (deathClip == null) return;
        PlayOneShotWithPitch(deathClip, deathVolume);
    }

    private void PlayRandomClip(AudioClip[] clips, float volume)
    {
        if (clips == null || clips.Length == 0) return;
        AudioClip clip = clips[Random.Range(0, clips.Length)];
        PlayOneShotWithPitch(clip, volume);
    }

    private void PlayOneShotWithPitch(AudioClip clip, float volume)
    {
        if (clip == null) return;
        audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        audioSource.PlayOneShot(clip, volume);
    }
}