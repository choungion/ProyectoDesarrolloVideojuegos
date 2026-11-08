using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public Damageable damageable;
    public Slider healthSlider;

    void Start()
    {
        if (damageable == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
                damageable = player.GetComponent<Damageable>();
        }

        if (healthSlider == null)
            healthSlider = GetComponent<Slider>();

        if (damageable == null || healthSlider == null)
        {
            Debug.LogError("HealthBarUI: No se encontró Damageable o Slider.");
            return;
        }

        damageable.healthChanged.AddListener(UpdateHealth);

        UpdateHealth(damageable.Health, damageable.MaxHealth);
    }

    void UpdateHealth(int currentHealth, int maxHealth)
    {
        healthSlider.minValue = 0;
        healthSlider.maxValue = 1;

        healthSlider.value = maxHealth > 0
            ? (float)currentHealth / maxHealth
            : 0;
    }

    void OnDestroy()
    {
        if (damageable != null)
            damageable.healthChanged.RemoveListener(UpdateHealth);
    }
}
