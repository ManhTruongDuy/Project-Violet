using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("Dependencies")]
    public CharacterStats stats;
    public Image healthBarFill;

    private void Start()
    {
        if (stats != null)
        {
            // Subscribe to event
            stats.OnHealthChanged += UpdateHealthUI;
            // Initial check
            UpdateHealthUI();
        }
    }

    private void OnDestroy()
    {
        if (stats != null)
        {
            stats.OnHealthChanged -= UpdateHealthUI;
        }
    }

    private void UpdateHealthUI()
    {
        if (healthBarFill != null && stats != null)
        {
            healthBarFill.fillAmount = stats.currentHealth / stats.maxHealth;
        }
    }
}
