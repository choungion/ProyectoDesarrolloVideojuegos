
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerParry : MonoBehaviour
{
    [Header("Configuracion")]
    public float parryDuration = 0.25f;
    public float parryCooldown = 0.6f;

    private float parryTimer = 0f;
    private float nextParryTime = 0f;

    private PlayerHealth playerHealth;

    void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (playerHealth != null &&
            playerHealth.IsDead)
            return;

        // L para realizar parry
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            if (Time.time >= nextParryTime)
            {
                parryTimer = parryDuration;

                nextParryTime =
                    Time.time + parryCooldown;

                Debug.Log("¡Parry activado!");
            }
        }

        if (parryTimer > 0f)
        {
            parryTimer -= Time.deltaTime;
        }
    }

    public bool IsParrying()
    {
        return parryTimer > 0f;
    }
}
