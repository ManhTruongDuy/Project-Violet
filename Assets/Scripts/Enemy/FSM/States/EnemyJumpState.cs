using UnityEngine;

public class EnemyJumpState : EnemyState
{
    public EnemyJumpState(Enemy _enemy, EnemyStateMachine _stateMachine, string _animBoolName) : base(_enemy, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        enemy.rb.AddForce(Vector2.up * enemy.jumpForce, ForceMode2D.Impulse);
    }

    public override void Update()
    {
        base.Update();
        
        
        if (enemy.target != null)
        {
             float xDir = (enemy.target.position.x - enemy.transform.position.x) > 0 ? 1 : -1;
             enemy.rb.linearVelocity = new Vector2(xDir * enemy.chaseSpeed * 0.7f, enemy.rb.linearVelocity.y);
             enemy.Flip();
        }

        
        if (enemy.rb.linearVelocity.y < 0)
        {
             
             
             
             
        }
        
        
        
        if (enemy.rb.linearVelocity.y <= 0.1f) 
        {
             
             Collider2D hit = Physics2D.OverlapCircle(enemy.transform.position, 0.5f, LayerMask.GetMask("Ground")); 
             
             
             
             if (Time.time > enemy.lastJumpTime + 0.5f) 
             {
                 stateMachine.ChangeState(enemy.battleState);
             }
        }
    }
}
