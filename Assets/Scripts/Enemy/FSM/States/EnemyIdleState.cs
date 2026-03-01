using UnityEngine;

public class EnemyIdleState : EnemyState
{
    public EnemyIdleState(Enemy _enemy, EnemyStateMachine _stateMachine, string _animBoolName) : base(_enemy, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        stateTimer = enemy.idleTime;
        enemy.rb.linearVelocity = Vector2.zero;
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer < 0)
        {
            if (enemy.canPatrol || enemy.canChase)
                stateMachine.ChangeState(enemy.moveState);
        }

        if (enemy.CheckPlayerDetected())
        {
            stateMachine.ChangeState(enemy.battleState);
        }
    }
}
