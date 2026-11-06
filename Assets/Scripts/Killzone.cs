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
    public int damage = 9999;

    void OnTriggerEnter2D(Collider2D other)
    {
        Damageable d = other.GetComponentInParent<Damageable>();
        if (d != null) d.Hit(damage, Vector2.zero);
    }
}