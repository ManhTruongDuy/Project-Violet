using UnityEngine;
using System.Collections;

public class CombatEntity : MonoBehaviour, IDamageable
{
    [Header("Combat Components")]
    [SerializeField] public CharacterStats stats;
    [SerializeField] public Rigidbody2D rb;
    [SerializeField] public SpriteRenderer sr;

    [Header("Hurt FX")]
    [SerializeField] protected Color flashColor = new Color(1f, 1f, 1f, 0.5f); 
    [SerializeField] protected float flashDuration = 0.1f;
    [SerializeField] protected int numberOfFlashes = 3;
    private Coroutine flashCoroutine;

    [Header("Knockback")]
    [SerializeField] protected float knockbackResistance = 0f; 

    protected virtual void Awake()
    {
        if (stats == null) stats = GetComponent<CharacterStats>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (sr == null) sr = GetComponentInChildren<SpriteRenderer>();
    }

    public virtual void Damage(float amount, Vector2 knockbackDir)
    {
        if (stats != null)
        {
            if (stats.IsDead) return;
            stats.TakeDamage(amount);
            
            if (stats.currentHealth <= 0)
            {
                Die();
                return;
            }
        }

        ApplyKnockback(knockbackDir);
        PlayHurtEffect();
    }
    
    public virtual void Die()
    {
        
        
        Destroy(gameObject); 
    }

    public virtual void Heal(float amount)
    {
        if (stats != null) stats.Heal(amount);
    }

    protected virtual void ApplyKnockback(Vector2 direction)
    {
        if (rb != null)
        {
            
            rb.linearVelocity = Vector2.zero; 
            rb.AddForce(direction * Mathf.Max(0f, 1f - knockbackResistance), ForceMode2D.Impulse);
        }
    }

    protected virtual void PlayHurtEffect()
    {
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        if (sr == null) yield break;

        Color originalColor = Color.white; 
        
        for (int i = 0; i < numberOfFlashes; i++)
        {
            sr.color = flashColor;
            yield return new WaitForSeconds(flashDuration);
            sr.color = originalColor;
            yield return new WaitForSeconds(flashDuration);
        }
        
        sr.color = originalColor;
    }
}
