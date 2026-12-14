using UnityEngine;

public class BanditAI : MonoBehaviour
{
    [Header("Detección")]
    public float detectionRange = 6f;
    public float attackRange = 2f;
    public float maxHeightDifference = 2f;

    [Header("Movimiento")]
    public float moveSpeed = 2f;

    [Header("Orientación")]
    public bool flipSpriteX = false;

    [Header("Ataque")]
    public float attackCooldown = 1.5f;
    public float attackDamage = 10f;

    private Transform player;
    private PlayerHealth playerHealth;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private EnemySFX enemySFX;

    private float nextAttackTime;
    private bool isDead = false;

    void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            playerHealth = playerObject.GetComponent<PlayerHealth>();
        }
        else
        {
            Debug.LogWarning(
                "BanditAI: No se encontró un jugador con Tag Player."
            );
        }

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemySFX = GetComponent<EnemySFX>();
    }

    void FixedUpdate()
    {
        if (isDead || player == null ||
            rb == null || animator == null)
            return;

        float horizontalDistance =
            Mathf.Abs(player.position.x - transform.position.x);

        float verticalDistance =
            Mathf.Abs(player.position.y - transform.position.y);

        if (horizontalDistance > detectionRange ||
            verticalDistance > maxHeightDifference)
        {
            StopMoving();
            animator.SetInteger("AnimState", 0);
            return;
        }

        float direction =
            Mathf.Sign(player.position.x - transform.position.x);

        // Perseguir al jugador
        if (horizontalDistance > attackRange)
        {
            rb.velocity = new Vector2(
                direction * moveSpeed,
                rb.velocity.y
            );

            animator.SetInteger("AnimState", 2);

            if (enemySFX != null)
                enemySFX.PlayStep();
        }
        else
        {
            StopMoving();
            animator.SetInteger("AnimState", 1);

            if (Time.time >= nextAttackTime)
            {
                animator.SetTrigger("Attack");

                if (enemySFX != null)
                    enemySFX.PlayAttack();

                nextAttackTime =
                    Time.time + attackCooldown;
            }
        }

        if (horizontalDistance > 0.05f &&
            spriteRenderer != null)
        {
            bool faceRight = direction > 0f;
            spriteRenderer.flipX = flipSpriteX ? faceRight : !faceRight;
        }
    }

    void StopMoving()
    {
        if (rb != null)
        {
            rb.velocity = new Vector2(
                0,
                rb.velocity.y
            );
        }
    }

    public void DealDamage()
    {
        if (isDead || player == null ||
            playerHealth == null)
            return;

        float horizontalDistance =
            Mathf.Abs(player.position.x - transform.position.x);

        float verticalDistance =
            Mathf.Abs(player.position.y - transform.position.y);

        if (horizontalDistance <= attackRange &&
            verticalDistance <= maxHeightDifference)
        {
            playerHealth.TakeDamage(attackDamage);

            Debug.Log(
                "Bandit golpeó al jugador. Daño: " +
                attackDamage
            );
        }
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;

        StopMoving();

        if (enemySFX != null)
            enemySFX.PlayDeath();

        if (animator != null)
        {
            animator.ResetTrigger("Attack");
            animator.SetTrigger("Death");
        }

        enabled = false;
    }
}