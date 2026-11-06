using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Enemigo de prueba: patrulla, da la vuelta en paredes y bordes.
/// Para el daño por contacto, agrega un hijo con Attack + Collider2D trigger.
/// El sprite se asume mirando a la derecha.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Damageable), typeof(Collider2D))]
public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public float wallCheckDistance = 0.2f;
    public float ledgeCheckDistance = 1f;
    public LayerMask groundLayer;

    Rigidbody2D rb;
    Damageable damageable;
    Collider2D col;
    int direction = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        damageable = GetComponent<Damageable>();
        col = GetComponent<Collider2D>();
    }

    void FixedUpdate()
    {
        if (!damageable.IsAlive)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }
        if (damageable.LockVelocity) return; // está en knockback

        Bounds b = col.bounds;
        float frontX = direction > 0 ? b.max.x : b.min.x;

        bool wallAhead = Physics2D.Raycast(new Vector2(frontX, b.center.y),
            Vector2.right * direction, wallCheckDistance, groundLayer);
        bool groundAhead = Physics2D.Raycast(new Vector2(frontX + 0.1f * direction, b.min.y + 0.1f),
            Vector2.down, ledgeCheckDistance, groundLayer);

        if (wallAhead || !groundAhead) Flip();

        rb.velocity = new Vector2(direction * speed, rb.velocity.y);
    }

    void Flip()
    {
        direction *= -1;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * direction;
        transform.localScale = s;
    }
}