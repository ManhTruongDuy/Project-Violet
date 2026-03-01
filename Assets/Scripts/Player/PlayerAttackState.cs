using UnityEngine;

public class PlayerAttackState : PlayerState
{
    private float attackTimer;
    private float attackDuration = 0.3f;
    private bool hasHit;
    
    public PlayerAttackState(Player player, PlayerStateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(0, 0);
        if (player.playerAudio != null) player.playerAudio.PlayAttack();

        attackTimer = attackDuration;
        hasHit = false;

        player.StartCoroutine(AttackDelayCoroutine());
    }

    private System.Collections.IEnumerator AttackDelayCoroutine()
    {
        yield return new WaitForSeconds(0.1f);
        AttackCheck();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        player.SetVelocity(0, 0);

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }

    private void AttackCheck()
    {
        // Get attack point from player
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackRange, player.enemyLayer);

        foreach(Collider2D enemy in hitEnemies)
        {
            IDamageable damageable = enemy.GetComponent<IDamageable>();
            if (damageable != null)
            {
                // Calculate Knockback from player to enemy
                Vector2 direction = (enemy.transform.position - player.transform.position).normalized;
                Vector2 knockback = new Vector2(direction.x > 0 ? 1 : -1, 0) * player.attackKnockback.x; 
                knockback.y = player.attackKnockback.y;

                damageable.Damage(player.attackDamage, knockback);
                Debug.Log($"Hit {enemy.name}");
            }
        }
    }
}
