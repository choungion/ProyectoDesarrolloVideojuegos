using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Salud del enemigo")]
    public float maxHealth = 100f;
    public float currentHealth;

    private Animator animator;
    private BanditAI banditAI;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        banditAI = GetComponent<BanditAI>();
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
            animator.SetTrigger("Hurt");
        }
    }

    void Die()
    {
        isDead = true;

        if (banditAI != null)
            banditAI.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
            rb.velocity = new Vector2(0, rb.velocity.y);

        animator.ResetTrigger("Attack");
        animator.SetTrigger("Death");

        Debug.Log("Bandit derrotado");
    }
}
