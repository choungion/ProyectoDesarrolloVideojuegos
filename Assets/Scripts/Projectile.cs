using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Flecha del jugador y también sirve para bolas de fuego, lanzas, piedras y hechizos de enemigos.
/// Prefab: SpriteRenderer + Rigidbody2D (Kinematic) + Collider2D (Is Trigger) + este script.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    public int damage = 15;
    public Vector2 knockback = new Vector2(3f, 1f);
    public float speed = 12f;
    public float lifetime = 3f;

    Rigidbody2D rb;
    Transform owner;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction, GameObject shooter)
    {
        owner = shooter.transform;
        direction = direction.normalized;
        rb.velocity = direction * speed;

        // Voltea el sprite si va hacia la izquierda
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (direction.x < 0 ? -1 : 1);
        transform.localScale = s;

        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;                              // ignora otros triggers
        if (owner != null && other.transform.IsChildOf(owner)) return; // ignora al que dispara


    EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();

    if (enemy != null)
    {
        enemy.TakeDamage(damage);
    }
    else
    {
        Damageable target = other.GetComponentInParent<Damageable>();

        if (target != null)
        {
            float dir = Mathf.Sign(rb.velocity.x);
            if (dir == 0) dir = 1;

            target.Hit(
                damage,
                new Vector2(knockback.x * dir, knockback.y)
            );
        }
    }
        Destroy(gameObject); // se destruye al chocar con cualquier cosa sólida
    }
}