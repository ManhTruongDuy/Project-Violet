using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    [Header("Health & Armor")]
    public float maxHealth = 100f;
    public float currentHealth;
    public float armor = 0f; // Reduces damage by flat amount or percentage, standard is flat for MMZ usually but we'll stick to simple flat reduction for now

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaRegenRate = 10f;
    public float staminaRegenDelay = 1f;
    private float lastStaminaUseTime;

    [Header("Invincibility")]
    public float damageImmunityDuration = 0.5f;
    private float lastDamageTime;

    public bool IsDead => currentHealth <= 0;
    
    public System.Action OnHealthChanged;
    public System.Action OnDeath;

    private void Awake()
    {
        currentHealth = maxHealth;
        currentStamina = maxStamina;
    }

    private void Start()
    {
        OnHealthChanged?.Invoke();
    }

    private void Update()
    {
        HandleStaminaRegen();
    }

    public void TakeDamage(float amount)
    {
        if (Time.time < lastDamageTime + damageImmunityDuration) return;

        float actualDamage = Mathf.Max(1, amount - armor); // Minimum 1 damage
        currentHealth -= actualDamage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        OnHealthChanged?.Invoke();
        
        lastDamageTime = Time.time;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        OnHealthChanged?.Invoke();
    }

    public bool UseStamina(float amount)
    {
        if (currentStamina >= amount)
        {
            currentStamina -= amount;
            lastStaminaUseTime = Time.time;
            return true;
        }
        return false;
    }

    private void HandleStaminaRegen()
    {
        if (Time.time >= lastStaminaUseTime + staminaRegenDelay)
        {
            currentStamina += staminaRegenRate * Time.deltaTime;
            currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        }
    }

    private bool isDeadFlag = false;

    private void Die()
    {
        if (isDeadFlag) return;
        isDeadFlag = true;

        // Handle death logic here or invoke event
        Debug.Log($"{gameObject.name} Has Died!");
        OnDeath?.Invoke();
    }
}
