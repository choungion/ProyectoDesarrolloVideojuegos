using System.Collections.Generic;
using UnityEngine;

public class MeleeDamage : MonoBehaviour
{
    [Header("Daño")]
    public float damage = 20f;

    private readonly HashSet<EnemyHealth> hitEnemies =
        new HashSet<EnemyHealth>();

    private void OnEnable()
    {
        hitEnemies.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void TryDamage(Collider2D other)
    {
        EnemyHealth enemy =
            other.GetComponentInParent<EnemyHealth>();

        if (enemy == null || hitEnemies.Contains(enemy))
            return;

        hitEnemies.Add(enemy);
        enemy.TakeDamage(damage);

        Debug.Log("Jugador golpeó al Bandit");
    }

    public void ResetHits()
    {
        hitEnemies.Clear();
    }
}
