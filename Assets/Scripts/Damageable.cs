using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;


/// <summary>
/// Vida, daño, invencibilidad temporal, knockback y muerte.
/// Va en el Player y en cualquier enemigo/objeto que pueda recibir daño.
/// </summary>
public class Damageable : MonoBehaviour
{
    [Header("Eventos (útiles para HUD, sonidos, vidas, etc.)")]
    public UnityEvent<int, Vector2> damageableHit;   // daño, knockback
    public UnityEvent<int, int> healthChanged;       // vida actual, vida máxima
    public UnityEvent damageableDeath;

    [Header("Vida")]
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private int _health = 100;
    [SerializeField] private bool _isAlive = true;

    [Header("Tiempos")]
    public float invincibilityTime = 0.5f;  // no recibe daño tras un golpe
    public float hitStunTime = 0.25f;       // no controla su velocidad (knockback)

    [Header("Muerte")]
    public bool destroyOnDeath = false;     // true para enemigos
    public float destroyDelay = 0.8f;

    Animator animator;
    Rigidbody2D rb;
    PlayerSFX playerSFX;
    EnemySFX enemySFX;
    bool isInvincible;
    float timeSinceHit;
    float stunTimer;

    public int MaxHealth => _maxHealth;
    public bool LockVelocity => stunTimer > 0f;

    public int Health
    {
        get => _health;
        private set
        {
            _health = Mathf.Clamp(value, 0, _maxHealth);
            healthChanged?.Invoke(_health, _maxHealth);
            if (_health <= 0) IsAlive = false;
        }
    }

    public bool IsAlive
    {
        get => _isAlive;
        private set
        {
            if (_isAlive == value) return;
            _isAlive = value;
            if (animator != null) animator.SetBool(AnimationStrings.isAlive, value);

            if (!value)
            {
                if (enemySFX != null) enemySFX.PlayDeath();
                damageableDeath?.Invoke();
                if (destroyOnDeath) Destroy(gameObject, Mathf.Max(destroyDelay, 0.35f));
            }
        }
    }

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        playerSFX = GetComponent<PlayerSFX>();
        enemySFX = GetComponent<EnemySFX>();
        _health = _maxHealth;
        if (animator != null) animator.SetBool(AnimationStrings.isAlive, true);
    }

    void Start()
    {
        healthChanged?.Invoke(_health, _maxHealth); // para que el HUD arranque lleno
    }

    void Update()
    {
        if (isInvincible)
        {
            timeSinceHit += Time.deltaTime;
            if (timeSinceHit >= invincibilityTime) isInvincible = false;
        }
        if (stunTimer > 0f) stunTimer -= Time.deltaTime;
    }

    /// <returns>true si el golpe realmente hizo daño.</returns>
    public bool Hit(int damage, Vector2 knockback)
    {
        if (!IsAlive || isInvincible) return false;

        isInvincible = true;
        timeSinceHit = 0f;
        stunTimer = hitStunTime;

        if (animator != null) animator.SetTrigger(AnimationStrings.hit);
        if (rb != null) rb.velocity = knockback;
        if (playerSFX != null) playerSFX.PlayHurt();
        if (enemySFX != null) enemySFX.PlayHurt();

        damageableHit?.Invoke(damage, knockback);
        Health -= damage;
        return true;
    }

    public void Heal(int amount)
    {
        if (!IsAlive) return;
        Health += amount;
    }
}