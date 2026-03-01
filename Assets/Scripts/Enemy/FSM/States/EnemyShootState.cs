using UnityEngine;

public class EnemyShootState : EnemyState
{
    public EnemyShootState(Enemy _enemy, EnemyStateMachine _stateMachine, string _animBoolName) : base(_enemy, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        if (enemy.rb.bodyType != RigidbodyType2D.Static) 
            enemy.rb.linearVelocity = Vector2.zero; 
        enemy.lastShootTime = Time.time;
        
        if (enemy.projectilePrefab != null && enemy.firePoint != null)
        {
             
             if (enemy.muzzleFlashPrefab1 != null) Object.Instantiate(enemy.muzzleFlashPrefab1, enemy.firePoint.position, Quaternion.identity);
             if (enemy.muzzleFlashPrefab2 != null) Object.Instantiate(enemy.muzzleFlashPrefab2, enemy.firePoint.position, Quaternion.identity);

             GameObject bullet = Object.Instantiate(enemy.projectilePrefab, enemy.firePoint.position, Quaternion.identity);
             Projectile p = bullet.GetComponent<Projectile>();
             if (p != null)
             {
                 
                 Vector2 dir = (enemy.target.position - enemy.firePoint.position).normalized;
                 p.Initialize(dir, "Enemy");
                 
                 Physics2D.IgnoreCollision(bullet.GetComponent<Collider2D>(), enemy.GetComponent<Collider2D>());
             }
        }
    }

    public override void Update()
    {
        base.Update();
        enemy.rb.linearVelocity = Vector2.zero; 

        
        if (Time.time > enemy.lastShootTime + enemy.attackDuration) 
        {
            stateMachine.ChangeState(enemy.battleState);
        }
    }
}
