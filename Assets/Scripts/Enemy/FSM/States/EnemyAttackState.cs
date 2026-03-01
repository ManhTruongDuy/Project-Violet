using UnityEngine;

public class EnemyAttackState : EnemyState
{
    public EnemyAttackState(Enemy _enemy, EnemyStateMachine _stateMachine, string _animBoolName) : base(_enemy, _stateMachine, _animBoolName)
    {
    }

    private float attackTimer;

    public override void Enter()
    {
        base.Enter();
        enemy.rb.linearVelocity = Vector2.zero; 
        enemy.lastAttackTime = Time.time;
        attackTimer = enemy.attackDuration;
        enemy.StartCoroutine(AttackDelayCoroutine());
    }

    private System.Collections.IEnumerator AttackDelayCoroutine()
    {
        yield return new WaitForSeconds(enemy.startAttackDelay);
        AttackCheck();
    }

    public override void Update()
    {
        base.Update();
        enemy.rb.linearVelocity = Vector2.zero; 

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0)
        {
             stateMachine.ChangeState(enemy.battleState);
        }
    }
    
    public void AttackCheck()
    {
         if (enemy.attackCheck == null) return;
         
         Collider2D[] hits = Physics2D.OverlapCircleAll(enemy.attackCheck.position, enemy.attackRange, enemy.targetLayer);
         foreach(var hit in hits)
         {
             IDamageable d = hit.GetComponent<IDamageable>();
             if(d != null)
             {
                 Vector2 direction = (hit.transform.position - enemy.transform.position).normalized;
                 Vector2 knockback = new Vector2(direction.x > 0 ? 1 : -1, 0) * enemy.attackKnockback.x;
                 knockback.y = enemy.attackKnockback.y;
                 
                 d.Damage(enemy.attackDamage, knockback);
             }
         }
    }
}
