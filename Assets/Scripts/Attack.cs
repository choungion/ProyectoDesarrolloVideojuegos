using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Hitbox que hace daño. Necesita un Collider2D con "Is Trigger" activado.
/// Sirve para la daga del jugador y para el daño por contacto de enemigos.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Attack : MonoBehaviour
{
    public int attackDamage = 10;
    public Vector2 knockback = new Vector2(4f, 2f); // x se invierte según el lado del golpe

    Damageable owner;

    void Awake()
    {
        owner = GetComponentInParent<Damageable>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Damageable target = collision.GetComponentInParent<Damageable>();
        if (target == null || target == owner) return; // no se golpea a sí mismo

        // El knockback siempre empuja al objetivo lejos del atacante
        Vector2 origin = owner != null ? owner.transform.position : transform.position;
        float dir = Mathf.Sign(target.transform.position.x - origin.x);
        if (dir == 0) dir = 1;

        target.Hit(attackDamage, new Vector2(knockback.x * dir, knockback.y));
    }
}