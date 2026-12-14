
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class MagicProjectile : MonoBehaviour
{
    [Header("Velocidad")]
    public float speed = 6f;
    public float returnedSpeed = 10f;
    public float lifeTime = 7f;

    [Header("Daño")]
    public int damage = 15;

    private Vector2 direction;
    private Transform boss;

    private bool canBeReturned;
    private bool isReturned;
    private bool hasHit;

    private Rigidbody2D rb;
    private Collider2D projectileCollider;
    private Collider2D daggerCollider;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        projectileCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        PlayerCombat playerCombat =
            FindFirstObjectByType<PlayerCombat>();

        if (playerCombat != null)
        {
            daggerCollider = playerCombat.meleeHitbox;
        }

        Destroy(gameObject, lifeTime);
    }

    public void Initialize(
        Vector2 newDirection,
        Transform bossTransform,
        bool parryable,
        int projectileDamage
    )
    {
        direction = newDirection.normalized;
        boss = bossTransform;
        canBeReturned = parryable;
        damage = projectileDamage;

        isReturned = false;
        hasHit = false;

        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }

        rb.velocity = direction * speed;
    }

    private void FixedUpdate()
    {
        if (hasHit || rb == null)
            return;

        float currentSpeed = isReturned
            ? returnedSpeed
            : speed;

        // No se recalcula la dirección al regresar.
        // Así el proyectil viaja en línea recta.
        rb.velocity = direction * currentSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        // Si la daga golpea el proyectil, lo devuelve.
        if (!isReturned &&
            canBeReturned &&
            daggerCollider != null &&
            other == daggerCollider)
        {
            ReturnToBoss();
            return;
        }

        // Si el proyectil devuelto golpea al jefe.
        if (isReturned)
        {
            BossController bossController =
                other.GetComponentInParent<BossController>();

            if (bossController == null && boss != null)
            {
                bossController =
                    boss.GetComponent<BossController>();
            }

            if (bossController != null)
            {
                hasHit = true;

                bossController.TakeDamage(damage);

                Destroy(gameObject);
                return;
            }
        }

        // Si el proyectil original golpea al jugador.
        if (!isReturned)
        {
            PlayerHealth playerHealth =
                other.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                hasHit = true;

                playerHealth.TakeDamage(damage);

                Destroy(gameObject);
            }
        }
    }

    private void ReturnToBoss()
    {
        if (isReturned || boss == null)
            return;

        isReturned = true;
        canBeReturned = false;

        // Calcula una única dirección hacia el jefe.
        direction = (
            (Vector2)boss.position -
            (Vector2)transform.position
        ).normalized;

        rb.velocity = direction * returnedSpeed;

        Debug.Log("¡Proyectil devuelto al jefe!");
    }
}
