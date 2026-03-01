using UnityEngine;

public class EnemyDeadState : EnemyState
{
    public EnemyDeadState(Enemy _enemy, EnemyStateMachine _stateMachine, string _animBoolName) : base(_enemy, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        enemy.rb.linearVelocity = Vector2.zero;
        enemy.rb.bodyType = RigidbodyType2D.Static; 
        
        Collider2D col = enemy.GetComponent<Collider2D>();
        if(col) col.enabled = false;
        
        
        MonoBehaviour.Destroy(enemy.gameObject, 3f);
    }
}
