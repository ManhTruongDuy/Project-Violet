using UnityEngine;

public class EnemyDummy : CombatEntity
{
    private void Start()
    {
        if (stats != null)
        {
            stats.maxHealth = 500f;
            stats.currentHealth = 500f;
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        CheckDamage(collision.gameObject);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        CheckDamage(collision.gameObject);
    }

    [Header("Combat Settings")]
    public float damage = 10f;
    public float knockbackForce = 5f;
    public LayerMask targetLayer;

    private void CheckDamage(GameObject target)
    {
        
        if (((1 << target.layer) & targetLayer) != 0)
        {
             IDamageable player = target.GetComponent<IDamageable>();
             if (player != null)
             {
                 Vector2 dir = (target.transform.position - transform.position).normalized;
                 
                 player.Damage(damage, dir * knockbackForce);
             }
        }
    }

    
    private void Update()
    {
        
    }
}
