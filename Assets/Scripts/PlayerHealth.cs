using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    [Header("Salud")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Interfaz")]
    public Slider healthSlider;

    [Header("Animacion")]
    public Animator playerAnimator;

    [Header("Efectos visuales")]
    public SpriteRenderer playerSprite;
    public Color healColor = new Color(0.4f, 0.7f, 1f, 1f);
    public Color damageColor = new Color(1f, 0.35f, 0.35f, 1f);
    public float healEffectDuration = 0.4f;
    public float damageEffectDuration = 0.2f;

    [Header("Pociones")]
    public int potions = 3;
    public GameObject[] potionIcons;

    private PlayerController playerController;
    private PlayerCombat playerCombat;
    private PlayerSFX playerSFX;
    private bool isDead = false;

    private Coroutine colorRoutine;
    private Color originalColor = Color.white;

    public event Action OnDeath;
    public bool IsDead => isDead;
    public bool IsInvulnerable { get; set; }


    private void Awake()
    {
        if (playerAnimator == null)
            playerAnimator = GetComponentInChildren<Animator>();

        if (playerSprite == null)
            playerSprite = GetComponentInChildren<SpriteRenderer>();

        if (playerSprite != null)
            originalColor = playerSprite.color;

        playerController = GetComponent<PlayerController>();
        playerCombat = GetComponent<PlayerCombat>();
        playerSFX = GetComponent<PlayerSFX>();
    }

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
        UpdatePotionHUD();
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.hKey.wasPressedThisFrame)
        {
            if (!isDead && potions > 0 &&
                currentHealth < maxHealth)
            {
                Heal(25f);
                potions--;
                UpdatePotionHUD();
            }
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead || IsInvulnerable || damage <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        UpdateHealthBar();

        if (playerSFX != null)
            playerSFX.PlayHurt();

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (playerAnimator != null)
                playerAnimator.SetTrigger("hurt");

            ShowColor(damageColor, damageEffectDuration);
        }

        Debug.Log("Vida del jugador: " + currentHealth);
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0 ||
            currentHealth >= maxHealth)
            return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        UpdateHealthBar();

        ShowColor(healColor, healEffectDuration);

        Debug.Log("Jugador curado. Vida: " + currentHealth);
    }

    private void ShowColor(Color color, float duration)
    {
        if (playerSprite == null)
            return;

        if (colorRoutine != null)
            StopCoroutine(colorRoutine);

        colorRoutine = StartCoroutine(ColorEffect(color, duration));
    }

    private IEnumerator ColorEffect(Color color, float duration)
    {
        playerSprite.color = color;

        yield return new WaitForSeconds(duration);

        playerSprite.color = originalColor;
        colorRoutine = null;
    }

    private void UpdateHealthBar()
    {
        if (healthSlider != null)
        {
            healthSlider.minValue = 0;
            healthSlider.maxValue = 1;
            healthSlider.value = currentHealth / maxHealth;
        }
    }

    private void UpdatePotionHUD()
    {
        if (potionIcons == null)
            return;

        for (int i = 0; i < potionIcons.Length; i++)
        {
            if (potionIcons[i] != null)
                potionIcons[i].SetActive(i < potions);
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (colorRoutine != null)
        {
            StopCoroutine(colorRoutine);
            colorRoutine = null;
        }

        if (playerSprite != null)
            playerSprite.color = originalColor;

        if (playerAnimator != null)
        {
            playerAnimator.ResetTrigger("hurt");
            playerAnimator.SetTrigger("death");
        }

        if (playerCombat != null)
            playerCombat.enabled = false;

        if (playerController != null)
            playerController.enabled = false;

        Debug.Log("El jugador ha muerto");

        OnDeath?.Invoke();
    }

    public void Revive()
    {
        if (!isDead)
            return;

        isDead = false;
        currentHealth = maxHealth;
        UpdateHealthBar();

        if (playerSprite != null)
            playerSprite.color = originalColor;

        if (playerAnimator != null)
        {
            playerAnimator.ResetTrigger("death");
            playerAnimator.Play("isMoving");
        }

        if (playerCombat != null)
            playerCombat.enabled = true;

        if (playerController != null)
            playerController.enabled = true;

        Debug.Log("Jugador revivido en el checkpoint");
    }
}