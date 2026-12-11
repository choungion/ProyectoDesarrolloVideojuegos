using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerRespawn : MonoBehaviour
{
    [Header("Tiempos")]
    [Tooltip("Segundos que se ve la animación de muerte antes de reaparecer")]
    [SerializeField] private float respawnDelay = 1f;

    [Tooltip("Invulnerabilidad tras reaparecer, para que el enemigo no lo mate otra vez")]
    [SerializeField] private float invulnerabilityAfterRespawn = 1.5f;

    [Header("Ajuste opcional")]
    [Tooltip("Desplazamiento respecto al checkpoint, si el jugador aparece dentro del suelo")]
    [SerializeField] private Vector3 spawnOffset = Vector3.zero;

    private PlayerHealth health;
    private Rigidbody2D body;

    private Vector3 respawnPoint;
    private bool isRespawning = false;

    private static bool hasCheckpoint;
    private static string checkpointScene;
    private static Vector3 checkpointPosition;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
        body = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDeath -= HandleDeath;
    }

    private void Start()
    {
        string scene = SceneManager.GetActiveScene().name;

        if (hasCheckpoint && checkpointScene == scene)
        {
            // Volvemos al mismo nivel: usamos el checkpoint guardado de ESTE nivel
            respawnPoint = checkpointPosition;
            TeleportTo(respawnPoint);
        }
        else
        {
            // Nivel nuevo: el inicio del nivel es el punto de respawn
            respawnPoint = transform.position;
            hasCheckpoint = true;
            checkpointScene = scene;
            checkpointPosition = respawnPoint;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Checkpoint"))
            return;

        respawnPoint = other.transform.position + spawnOffset;

        checkpointPosition = respawnPoint;
        checkpointScene = SceneManager.GetActiveScene().name;
        hasCheckpoint = true;

        Debug.Log("Checkpoint guardado en " + respawnPoint);
    }

    private void HandleDeath()
    {
        if (isRespawning)
            return;

        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;

        // PlayerHealth ya desactivó el control, así que el jugador no se mueve
        yield return new WaitForSeconds(respawnDelay);

        TeleportTo(respawnPoint);
        health.Revive();

        if (invulnerabilityAfterRespawn > 0f)
        {
            health.IsInvulnerable = true;
            yield return new WaitForSeconds(invulnerabilityAfterRespawn);
            health.IsInvulnerable = false;
        }

        isRespawning = false;
    }

    private void TeleportTo(Vector3 position)
    {
        if (body != null)
        {
            // Unity 6: cambia velocity por linearVelocity
            body.velocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.position = position;
        }
        else
        {
            transform.position = position;
        }
    }

}
