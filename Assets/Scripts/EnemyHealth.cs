using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Salud del enemigo")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Al morir")]
    public bool destroyAfterDeath = true;
    public float destroyDelay = 1.2f;

    private Animator animator;
    private BanditAI banditAI;
    private EnemySFX enemySFX;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        banditAI = GetComponent<BanditAI>();
        enemySFX = GetComponent<EnemySFX>();
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        Debug.Log("Vida del Bandit: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (enemySFX != null)
                enemySFX.PlayHurt();

            if (animator != null)
                animator.SetTrigger("Hurt");
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;

        if (enemySFX != null)
            enemySFX.PlayDeath();

        if (banditAI != null)
            banditAI.enabled = false;

        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false;
        }

        if (animator != null)
        {
            animator.ResetTrigger("Attack");
            animator.SetTrigger("Death");
        }

        if (destroyAfterDeath)
        {
            Destroy(gameObject, destroyDelay);
        }

        Debug.Log("Bandit derrotado");
    }
}