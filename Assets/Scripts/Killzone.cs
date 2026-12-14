using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Zona de muerte (vacío, foso, pinchos). Collider2D con Is Trigger.
/// Caer = perder la vida actual, como indica el GDD (Nivel 1).
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class KillZone : MonoBehaviour
{
    [Header("Daño")]
    [SerializeField] private float damage = 9999f;

    [Header("Filtro")]
    [SerializeField] private string playerTag = "Player";

    [SerializeField] private bool ignoreInvulnerability = true;

    //[Header("Debug")]
    //[SerializeField] private bool showDebugLog = true;

    private void Reset()
    {
        // Al añadir el script desde el Inspector, deja el collider como trigger.
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryKill(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // Red de seguridad: si el jugador reaparece dentro de la zona o entra
        // estando invulnerable, se reintenta en el siguiente frame.
        TryKill(other);
    }

    private void TryKill(Collider2D other)
    {
        if (!string.IsNullOrEmpty(playerTag) && !other.CompareTag(playerTag))
            return;

        // GetComponentInParent: funciona aunque el collider esté en un hijo del Player.
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null || health.IsDead)
            return;

        if (ignoreInvulnerability)
            health.IsInvulnerable = false;

        // Garantiza la muerte aunque el daño configurado sea bajo.
        float finalDamage = Mathf.Max(damage, health.currentHealth);
        health.TakeDamage(finalDamage);

        Debug.Log($"[KillZone] {other.name} cayó en {name}. Vida: {health.currentHealth}");
    }
}