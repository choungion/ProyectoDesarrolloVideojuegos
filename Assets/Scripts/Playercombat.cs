using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerController), typeof(Damageable))]
public class PlayerCombat : MonoBehaviour
{
    [Header("Daga")]
    public Collider2D meleeHitbox;
    public float meleeDuration = 0.15f;
    public float meleeCooldown = 0.35f;

    [Header("Arco")]
    public Projectile arrowPrefab;
    public Transform firePoint;
    public float bowCooldown = 0.7f;
    public int arrows = 10;
    public UnityEvent<int> arrowsChanged;

    [Header("Sincronizacion del arco")]
    [Tooltip("Tiempo de respaldo si el Animation Event no funciona")]
    public float arrowReleaseDelay = 0.35f;

    private PlayerController controller;
    private Damageable damageable;
    private Animator animator;
    private PlayerSFX playerSFX;

    private float nextMeleeTime;
    private float nextBowTime;

    private bool pendingArrow;
    private bool facingRightAtShot;
    private Coroutine arrowRoutine;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        damageable = GetComponent<Damageable>();
        animator = GetComponent<Animator>();
        playerSFX = GetComponent<PlayerSFX>();

        if (meleeHitbox != null)
            meleeHitbox.enabled = false;
    }

    void Start()
    {
        arrowsChanged?.Invoke(arrows);
    }

    bool CanAct =>
        damageable != null &&
        damageable.IsAlive &&
        !damageable.LockVelocity;

    void Update()
    {
        if (Keyboard.current == null)
            return;

        // Daga: J
        if (Keyboard.current.jKey.wasPressedThisFrame)
            TryMeleeAttack();

        // Arco: K
        if (Keyboard.current.kKey.wasPressedThisFrame)
            TryRangedAttack();
    }

    // =========================
    // ATAQUE CON DAGA
    // =========================

    void TryMeleeAttack()
    {
        if (!CanAct || Time.time < nextMeleeTime)
            return;

        nextMeleeTime = Time.time + meleeCooldown;

        if (playerSFX != null)
            playerSFX.PlayAttack();

        if (animator != null)
            animator.SetTrigger(AnimationStrings.attack);

        StartCoroutine(MeleeRoutine());
    }

    void UpdateMeleeDirection()
    {
        if (meleeHitbox == null)
            return;

        float direction = controller.IsFacingRight ? 1f : -1f;

        if (transform.lossyScale.x < 0f)
            direction *= -1f;

        Vector3 position = meleeHitbox.transform.localPosition;
        position.x = 0.8f * direction;

        meleeHitbox.transform.localPosition = position;
    }

    IEnumerator MeleeRoutine()
    {
        if (meleeHitbox == null)
            yield break;

        UpdateMeleeDirection();

        MeleeDamage meleeDamage =
            meleeHitbox.GetComponent<MeleeDamage>();

        if (meleeDamage != null)
            meleeDamage.ResetHits();

        meleeHitbox.enabled = true;

        yield return new WaitForSeconds(meleeDuration);

        meleeHitbox.enabled = false;
    }

    // =========================
    // ATAQUE CON ARCO
    // =========================

    void TryRangedAttack()
    {
        if (!CanAct ||
            arrows <= 0 ||
            pendingArrow ||
            Time.time < nextBowTime ||
            arrowPrefab == null ||
            firePoint == null ||
            animator == null)
            return;

        nextBowTime = Time.time + bowCooldown;

        arrows--;
        arrowsChanged?.Invoke(arrows);

        pendingArrow = true;
        facingRightAtShot = controller.IsFacingRight;

        animator.ResetTrigger(AnimationStrings.rangedAttack);
        animator.SetTrigger(AnimationStrings.rangedAttack);

        Debug.Log("ATAQUE CON ARCO ACTIVADO");

        // Respaldo por si el Animation Event no se ejecuta
        arrowRoutine = StartCoroutine(ArrowReleaseRoutine());
    }

    IEnumerator ArrowReleaseRoutine()
    {
        yield return new WaitForSeconds(arrowReleaseDelay);

        if (pendingArrow)
        {
            Debug.Log("Disparo mediante tiempo de respaldo");
            ShootArrow();
        }

        arrowRoutine = null;
    }

    // Animation Event: colocar donde se suelta la cuerda
    public void ShootArrow()
    {
        Debug.Log("EVENTO SHOOT ARROW EJECUTADO");

        if (!pendingArrow)
            return;

        pendingArrow = false;

        if (!CanAct || arrowPrefab == null || firePoint == null)
            return;

        if (playerSFX != null)
            playerSFX.PlayBowAttack();

        Vector2 direction = facingRightAtShot
            ? Vector2.right
            : Vector2.left;

        Vector3 spawnPosition = firePoint.position;

        float offset = Mathf.Abs(firePoint.localPosition.x);

        spawnPosition.x = transform.position.x +
            (facingRightAtShot ? offset : -offset);

        Projectile arrow = Instantiate(
            arrowPrefab,
            spawnPosition,
            Quaternion.identity
        );

        arrow.Launch(direction, gameObject);

        Debug.Log("FLECHA DISPARADA");
    }

    // =========================
    // PLAYER INPUT
    // =========================

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started)
            TryMeleeAttack();
    }

    public void OnRangedAttack(InputAction.CallbackContext context)
    {
        if (context.started)
            TryRangedAttack();
    }

    public void AddArrows(int amount)
    {
        arrows += amount;
        arrowsChanged?.Invoke(arrows);
    }
}