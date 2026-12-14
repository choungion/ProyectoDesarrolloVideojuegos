
using System.Collections;
using UnityEngine;

public class BossController : MonoBehaviour
{
    [Header("Vida del jefe")]
    public int maxHealth = 300;
    private int currentHealth;
    private bool isDead = false;

    [Header("Jugador")]
    public Transform player;

    [Header("Patrullaje")]
    public Transform patrolLeft;
    public Transform patrolRight;
    public float patrolSpeed = 2f;
    public float patrolDistance = 3f;

    private float initialX;
    private int patrolDirection = 1;

    [Header("Partes del jefe")]
    public Transform fistHand;
    public Transform magicHand;

    [Header("Puntos de lanzamiento de magia")]
    public Transform magicHandPoint;
    public Transform mouthPoint;

    [Header("Ataque de puño")]
    public int meleeDamage = 20;
    public float fistSpeed = 7f;
    public float fistReturnSpeed = 8f;
    public float fistReach = 2f;
    public float fistDropDistance = 2.5f;
    public float fistHitRadius = 0.6f;
    public float fistRestTime = 0.3f;

    private Vector3 fistStartLocalPosition;
    private bool isAttacking = false;

    [Header("Ataques mágicos")]
    public GameObject magicProjectile;
    public int handMagicDamage = 15;
    public int mouthMagicDamage = 20;

    [Range(0f, 1f)]
    public float handMagicReturnChance = 1f;

    [Range(0f, 1f)]
    public float mouthMagicReturnChance = 1f;

    [Header("Tiempo entre ataques")]
    public float attackCooldown = 1.5f;

    [Header("Interfaz de victoria")]
    public GameObject victoryPanel;

    private void Start()
    {
        currentHealth = maxHealth;
        initialX = transform.position.x;

        if (fistHand != null)
        {
            fistStartLocalPosition = fistHand.localPosition;
        }
        else
        {
            Debug.LogWarning("No has asignado fistHand en el Inspector.");
        }

        if (player == null)
        {
            PlayerHealth playerHealth =
                FindFirstObjectByType<PlayerHealth>();

            if (playerHealth != null)
            {
                player = playerHealth.transform;
            }
        }

        if (magicProjectile == null)
        {
            Debug.LogWarning("No has asignado el prefab MagicProjectile.");
        }

        StartCoroutine(BattleLoop());
    }

    private void Update()
    {
        if (isDead || isAttacking)
            return;

        Patrol();
    }

    // --------------------------------------------------
    // PATRULLAJE
    // --------------------------------------------------

    private void Patrol()
    {
        float leftLimit;
        float rightLimit;

        if (patrolLeft != null && patrolRight != null)
        {
            leftLimit = patrolLeft.position.x;
            rightLimit = patrolRight.position.x;
        }
        else
        {
            leftLimit = initialX - patrolDistance;
            rightLimit = initialX + patrolDistance;
        }

        transform.position +=
            Vector3.right * patrolDirection * patrolSpeed * Time.deltaTime;

        if (transform.position.x >= rightLimit)
        {
            patrolDirection = -1;
        }
        else if (transform.position.x <= leftLimit)
        {
            patrolDirection = 1;
        }
    }

    // --------------------------------------------------
    // CICLO DE ATAQUES
    // --------------------------------------------------

    private IEnumerator BattleLoop()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(attackCooldown);

            if (isDead)
                yield break;

            if (player == null)
                continue;

            yield return StartCoroutine(AttackWithFist());

            if (isDead)
                yield break;

            yield return new WaitForSeconds(0.4f);

            AttackWithMagicHand();

            yield return new WaitForSeconds(0.5f);

            AttackWithMouth();
        }
    }

    // --------------------------------------------------
    // ATAQUE DE PUÑO
    // --------------------------------------------------

    private IEnumerator AttackWithFist()
    {
        if (fistHand == null || player == null)
            yield break;

        isAttacking = true;

        // Calcula la posición horizontal del jugador
        // usando las coordenadas locales del jefe.
        Vector3 playerLocalPosition =
            transform.InverseTransformPoint(player.position);

        float targetX = Mathf.Clamp(
            playerLocalPosition.x,
            -fistReach,
            fistReach
        );

        // El puño se desplaza hacia el jugador y baja.
        Vector3 targetLocalPosition = fistStartLocalPosition;
        targetLocalPosition.x = targetX;
        targetLocalPosition.y =
            fistStartLocalPosition.y - fistDropDistance;

        // Movimiento de bajada.
        yield return StartCoroutine(
            MoveFist(targetLocalPosition, fistSpeed)
        );

        // Comprueba si el puño alcanzó al jugador.
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            fistHand.position,
            fistHitRadius
        );

        foreach (Collider2D hit in hits)
        {
            PlayerHealth playerHealth =
                hit.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(meleeDamage);
                break;
            }
        }

        yield return new WaitForSeconds(fistRestTime);

        // El puño regresa a su posición inicial.
        yield return StartCoroutine(
            MoveFist(fistStartLocalPosition, fistReturnSpeed)
        );

        isAttacking = false;
    }

    private IEnumerator MoveFist(
        Vector3 targetPosition,
        float speed
    )
    {
        while (Vector3.Distance(
            fistHand.localPosition,
            targetPosition
        ) > 0.03f)
        {
            fistHand.localPosition = Vector3.MoveTowards(
                fistHand.localPosition,
                targetPosition,
                speed * Time.deltaTime
            );

            yield return null;
        }

        fistHand.localPosition = targetPosition;
    }

    // --------------------------------------------------
    // ATAQUES MÁGICOS
    // --------------------------------------------------

    private void AttackWithMagicHand()
    {
        if (magicHandPoint == null)
        {
            Debug.LogWarning("No has asignado magicHandPoint.");
            return;
        }

        bool canBeReturned =
            Random.value <= handMagicReturnChance;

        LaunchMagic(
            magicHandPoint,
            canBeReturned,
            handMagicDamage
        );
    }

    private void AttackWithMouth()
    {
        if (mouthPoint == null)
        {
            Debug.LogWarning("No has asignado mouthPoint.");
            return;
        }

        bool canBeReturned =
            Random.value <= mouthMagicReturnChance;

        LaunchMagic(
            mouthPoint,
            canBeReturned,
            mouthMagicDamage
        );
    }

    private void LaunchMagic(
        Transform attackPoint,
        bool canBeReturned,
        int damage
    )
    {
        if (magicProjectile == null || player == null)
            return;

        Vector2 direction =
            ((Vector2)player.position -
             (Vector2)attackPoint.position).normalized;

        GameObject projectileObject = Instantiate(
            magicProjectile,
            attackPoint.position,
            Quaternion.identity
        );

        MagicProjectile projectile =
            projectileObject.GetComponent<MagicProjectile>();

        if (projectile != null)
        {
            projectile.Initialize(
                direction,
                transform,
                canBeReturned,
                damage
            );
        }
        else
        {
            Debug.LogWarning(
                "El prefab no tiene el script MagicProjectile."
            );
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMagic();
        }
    }

    // --------------------------------------------------
    // RECIBIR DAÑO
    // --------------------------------------------------

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log(
            "El jefe recibió " + damage +
            " de daño. Vida restante: " + currentHealth
        );

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayHit();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // --------------------------------------------------
    // MUERTE DEL JEFE
    // --------------------------------------------------

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        StopAllCoroutines();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBossDeath();
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }

        Debug.Log("¡El jefe ha sido derrotado!");

        Destroy(gameObject, 1.5f);
    }

    // --------------------------------------------------
    // GIZMOS
    // --------------------------------------------------

    private void OnDrawGizmosSelected()
    {
        if (fistHand != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(
                fistHand.position,
                fistHitRadius
            );
        }

        if (patrolLeft != null && patrolRight != null)
        {
            Gizmos.color = Color.yellow;

            Gizmos.DrawLine(
                patrolLeft.position,
                patrolRight.position
            );
        }
        else
        {
            float centerX = Application.isPlaying
                ? initialX
                : transform.position.x;

            Gizmos.color = Color.yellow;

            Gizmos.DrawLine(
                new Vector3(centerX - patrolDistance,
                    transform.position.y, 0),
                new Vector3(centerX + patrolDistance,
                    transform.position.y, 0)
            );
        }
    }
}

