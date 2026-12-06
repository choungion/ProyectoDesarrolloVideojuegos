using UnityEngine;

public class FortressMovingPlatform : MonoBehaviour
{
    [Header("Recorrido")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 3.5f;
    [SerializeField] private float waitTimeAtEnds = 0.4f;

    [Header("Arrastre del jugador")]
    [SerializeField] private string playerTag = "Player";

    private Vector3 targetPos;
    private Vector3 lastPos;
    private float waitTimer;

    private void Start()
    {
        if (pointA != null)
            transform.position = pointA.position;

        targetPos = pointB != null ? pointB.position : transform.position;
        lastPos = transform.position;
    }

    private void FixedUpdate()
    {
        if (pointA == null || pointB == null) return;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.fixedDeltaTime;
            lastPos = transform.position;
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            speed * Time.fixedDeltaTime
        );

        Vector3 delta = transform.position - lastPos;
        lastPos = transform.position;

        // Mueve al jugador junto con la plataforma si está apoyado encima
        if (delta.sqrMagnitude > 0f)
        {
            Collider2D[] hits = Physics2D.OverlapBoxAll(
                transform.position + Vector3.up * 0.25f,
                new Vector2(GetComponent<Collider2D>()?.bounds.size.x ?? 2f, 0.35f),
                0f
            );

            foreach (Collider2D hit in hits)
            {
                if (hit.CompareTag(playerTag))
                {
                    hit.transform.position += delta;
                }
            }
        }

        if (Vector3.Distance(transform.position, targetPos) < 0.02f)
        {
            targetPos = (Vector3.Distance(targetPos, pointA.position) < 0.05f)
                ? pointB.position
                : pointA.position;
            waitTimer = waitTimeAtEnds;
        }
    }

    private void OnDrawGizmos()
    {
        if (pointA != null && pointB != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(pointA.position, pointB.position);
            Gizmos.DrawWireSphere(pointA.position, 0.2f);
            Gizmos.DrawWireSphere(pointB.position, 0.2f);
        }
    }
}