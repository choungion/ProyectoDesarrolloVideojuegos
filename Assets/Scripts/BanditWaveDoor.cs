using System.Collections.Generic;
using UnityEngine;

public class BanditWaveDoor : MonoBehaviour
{
    [Header("Enemigos a derrotar (3 Bandits)")]
    [SerializeField] private List<EnemyHealth> requiredBandits = new List<EnemyHealth>();

    [Header("Sprite y colisión de la puerta")]
    [SerializeField] private GameObject doorTargetObject;
    [SerializeField] private SpriteRenderer doorSpriteRenderer;
    [SerializeField] private Collider2D doorBlockerCollider;
    [SerializeField] private bool deactivateObjectOnOpen = true;

    [Header("Sonido de puerta abriéndose")]
    [SerializeField] private AudioClip openDoorClip;
    [SerializeField] [Range(0f, 1f)] private float openDoorVolume = 0.8f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.95f, 1.05f);

    private bool isOpened = false;
    private int lastLoggedRemaining = -1;

    private void Awake()
    {
        if (doorTargetObject == null)
            doorTargetObject = gameObject;

        if (doorSpriteRenderer == null)
            doorSpriteRenderer = doorTargetObject.GetComponent<SpriteRenderer>();

        if (doorBlockerCollider == null)
            doorBlockerCollider = doorTargetObject.GetComponent<Collider2D>();

        if (doorBlockerCollider != null)
            doorBlockerCollider.isTrigger = false;
    }

    private void Start()
    {
        if (requiredBandits == null || requiredBandits.Count == 0)
        {
            requiredBandits = new List<EnemyHealth>(
                FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None)
            );
        }

        Debug.Log($"BanditWaveDoor: Vigilando {requiredBandits.Count} enemigos.");
    }

    private void Update()
    {
        if (isOpened)
            return;

        CheckBanditsDefeated();
    }

    private void CheckBanditsDefeated()
    {
        if (requiredBandits == null || requiredBandits.Count == 0)
            return;

        int remaining = 0;
        for (int i = 0; i < requiredBandits.Count; i++)
        {
            EnemyHealth bandit = requiredBandits[i];
            if (bandit != null && bandit.gameObject.activeInHierarchy && bandit.currentHealth > 0f)
            {
                remaining++;
            }
        }

        if (remaining != lastLoggedRemaining)
        {
            lastLoggedRemaining = remaining;
            Debug.Log($"BanditWaveDoor: Bandits restantes = {remaining}");
        }

        if (remaining == 0)
        {
            OpenDoor();
        }
    }

    private void PlayOpenDoorSound()
    {
        if (openDoorClip == null)
            return;

        Vector3 soundPos = doorTargetObject != null
            ? doorTargetObject.transform.position
            : transform.position;

        GameObject tempAudioObj = new GameObject("DoorOpenSFX");
        tempAudioObj.transform.position = soundPos;

        AudioSource tempSource = tempAudioObj.AddComponent<AudioSource>();
        tempSource.clip = openDoorClip;
        tempSource.volume = openDoorVolume;
        tempSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        tempSource.spatialBlend = 0f;
        tempSource.playOnAwake = false;
        tempSource.loop = false;
        tempSource.Play();

        Destroy(tempAudioObj, openDoorClip.length / Mathf.Max(0.1f, Mathf.Abs(tempSource.pitch)) + 0.25f);
    }

    private void OpenDoor()
    {
        if (isOpened)
            return;

        isOpened = true;

        PlayOpenDoorSound();

        if (doorBlockerCollider != null)
            doorBlockerCollider.enabled = false;

        if (doorSpriteRenderer != null)
            doorSpriteRenderer.enabled = false;

        if (deactivateObjectOnOpen && doorTargetObject != null)
            doorTargetObject.SetActive(false);

        Debug.Log("BanditWaveDoor: Puerta abierta y desactivada.");
    }
}