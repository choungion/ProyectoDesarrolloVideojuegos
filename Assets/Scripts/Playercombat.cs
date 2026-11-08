using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>
/// Ataque cuerpo a cuerpo (daga) y a distancia (arco) del jugador.
/// Los métodos OnAttack / OnRangedAttack se conectan en el PlayerInput igual que OnMove.
/// </summary>
[RequireComponent(typeof(PlayerController), typeof(Damageable))]
public class PlayerCombat : MonoBehaviour
{
    [Header("Daga")]
    public Collider2D meleeHitbox;        // hijo con Attack + Collider2D trigger
    public float meleeDuration = 0.15f;   // tiempo que el hitbox está activo
    public float meleeCooldown = 0.35f;

    [Header("Arco")]
    public Projectile arrowPrefab;
    public Transform firePoint;           // hijo del Player, delante del arco
    public float bowCooldown = 0.6f;
    public int arrows = 10;
    public UnityEvent<int> arrowsChanged; // para el HUD / inventario

    PlayerController controller;
    Damageable damageable;
    Animator animator;
    float nextMeleeTime;
    float nextBowTime;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        damageable = GetComponent<Damageable>();
        animator = GetComponent<Animator>();
        if (meleeHitbox != null) meleeHitbox.enabled = false;
    }

    void Start()
    {
        arrowsChanged?.Invoke(arrows);
    }

    bool CanAct => damageable.IsAlive && !damageable.LockVelocity;

    // --- ATAJOS DE TECLADO TEMPORALES (Para probar sin Player Input) ---

    void Update()
    {
        // Daga: J
        if (Keyboard.current != null &&
            Keyboard.current.jKey.wasPressedThisFrame &&
            CanAct &&
            Time.time >= nextMeleeTime)
        {
            nextMeleeTime = Time.time + meleeCooldown;

            if (animator != null)
                animator.SetTrigger(AnimationStrings.attack);

            StartCoroutine(MeleeRoutine());
        }

        // Arco: K
        if (Keyboard.current != null &&
            Keyboard.current.kKey.wasPressedThisFrame &&
            CanAct &&
            arrows > 0 &&
            Time.time >= nextBowTime)
        {
            nextBowTime = Time.time + bowCooldown;

            arrows--;
            arrowsChanged?.Invoke(arrows);

            if (animator != null)
                animator.SetTrigger(AnimationStrings.rangedAttack);

            if (arrowPrefab != null && firePoint != null)
            {
                Vector2 direction = controller.IsFacingRight
                    ? Vector2.right
                    : Vector2.left;

                Vector3 spawnPosition = firePoint.position;
                spawnPosition.x = transform.position.x +
                    (controller.IsFacingRight ? 0.6f : -0.6f);

                Projectile arrow = Instantiate(
                    arrowPrefab,
                    spawnPosition,
                    Quaternion.identity
                );

                arrow.Launch(direction, gameObject);
            }
        }
    }

    // -------------------------------------------------------------------

    // Métodos para el Player Input (si luego decides conectarlos)
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started && CanAct && Time.time >= nextMeleeTime)
        {
            nextMeleeTime = Time.time + meleeCooldown;
            if (animator != null) animator.SetTrigger(AnimationStrings.attack);
            StartCoroutine(MeleeRoutine());
        }
    }

    void UpdateMeleeDirection()
    {
        if (meleeHitbox == null)
            return;

        Transform hitboxTransform = meleeHitbox.transform;

        float direction = controller.IsFacingRight ? 1f : -1f;

        // Compensar si el jugador gira con Scale X negativo
        if (transform.lossyScale.x < 0f)
        {
            direction *= -1f;
        }

        Vector3 position = hitboxTransform.localPosition;

        position.x = 0.8f * direction;

        hitboxTransform.localPosition = position;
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


    public void OnRangedAttack(InputAction.CallbackContext context)
    {
        if (context.started && CanAct && arrows > 0 && Time.time >= nextBowTime)
        {
            nextBowTime = Time.time + bowCooldown;
            arrows--;
            arrowsChanged?.Invoke(arrows);

            if (animator != null) animator.SetTrigger(AnimationStrings.rangedAttack);

            if (arrowPrefab != null && firePoint != null)
            {
                Projectile arrow = Instantiate(arrowPrefab, firePoint.position, Quaternion.identity);
                arrow.Launch(controller.IsFacingRight ? Vector2.right : Vector2.left, gameObject);
            }
        }
    }

    public void AddArrows(int amount)
    {
        arrows += amount;
        arrowsChanged?.Invoke(arrows);
    }
}