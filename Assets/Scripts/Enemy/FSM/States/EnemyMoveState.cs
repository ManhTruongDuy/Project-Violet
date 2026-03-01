using UnityEngine;

public class EnemyMoveState : EnemyState
{
    public EnemyMoveState(Enemy _enemy, EnemyStateMachine _stateMachine, string _animBoolName) : base(_enemy, _stateMachine, _animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        if (enemy.CheckPlayerDetected())
        {
            stateMachine.ChangeState(enemy.battleState);
            return;
        }

        if (enemy.canPatrol && enemy.patrolPoints.Length > 0)
        {
            Transform targetPoint = enemy.patrolPoints[enemy.currentPatrolIndex];
            
            // Wall/Obstacle Check
            float direction = targetPoint.position.x > enemy.transform.position.x ? 1 : -1;
            RaycastHit2D hitWall = Physics2D.Raycast(enemy.transform.position, Vector2.right * direction, 0.7f, enemy.groundLayer);
            
            if (hitWall.collider != null)
            {
                // Hit wall -> Switch to next point immediately or Wait
                // If standard patrol, maybe go to next point?
                enemy.currentPatrolIndex++;
                if (enemy.currentPatrolIndex >= enemy.patrolPoints.Length)
                    enemy.currentPatrolIndex = 0;
                return;
            }

            // Move using Rigidbody for Physics collision support
            // Normalize direction
            enemy.rb.linearVelocity = new Vector2(direction * enemy.moveSpeed, enemy.rb.linearVelocity.y);
            
            // Flip
            if (direction > 0) enemy.transform.localScale = new Vector3(1, 1, 1);
            else enemy.transform.localScale = new Vector3(-1, 1, 1);

            // Distance Check
            if (Mathf.Abs(enemy.transform.position.x - targetPoint.position.x) < enemy.patrolPointThreshold)
            {
                enemy.rb.linearVelocity = new Vector2(0, enemy.rb.linearVelocity.y); // Stop
                enemy.currentPatrolIndex++;
                if (enemy.currentPatrolIndex >= enemy.patrolPoints.Length)
                    enemy.currentPatrolIndex = 0;

                stateMachine.ChangeState(enemy.idleState);
            }
        }
        else
        {
            stateMachine.ChangeState(enemy.idleState);
        }
    }
}
