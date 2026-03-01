using UnityEngine;

public class EnemyBattleState : EnemyState
{
    public EnemyBattleState(Enemy _enemy, EnemyStateMachine _stateMachine, string _animBoolName) : base(_enemy, _stateMachine, _animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        if (enemy.target == null)
        {
            stateMachine.ChangeState(enemy.idleState);
            return;
        }
        
        enemy.Flip(); 

        float dist = Vector2.Distance(enemy.transform.position, enemy.target.position);
        float xDist = Mathf.Abs(enemy.transform.position.x - enemy.target.position.x);
        
        // DEBUG: Why acting?
        Debug.Log($"[Battle] Dist: {xDist:F2} | AtkDist: {enemy.attackDistance} | ShootDist: {enemy.shootDistance}");

        // ... existing aggro check ...

        if (xDist > enemy.aggroRange && !enemy.canChase) 
        {
             stateMachine.ChangeState(enemy.idleState);
             return;
        }

        enemy.anim.SetBool("isMoving", Mathf.Abs(enemy.rb.linearVelocity.x) > 0.1f);

        // Melee Logic
        if (enemy.canMelee && xDist <= enemy.attackDistance && Mathf.Abs(enemy.transform.position.y - enemy.target.position.y) < 1.5f)
        {
            if (Time.time >= enemy.lastAttackTime + enemy.attackCooldown)
            {
                Debug.Log("[Battle] Entering Attack State!");
                stateMachine.ChangeState(enemy.attackState);
                return;
            }
        }

        // Shoot Logic
        bool prioritizeChase = enemy.canMelee && xDist > enemy.attackDistance;
        if (!prioritizeChase && enemy.canShoot && xDist <= enemy.shootDistance)
        {
            if (Time.time >= enemy.lastShootTime + enemy.shootCooldown)
            {
                Debug.Log("[Battle] Entering Shoot State!");
                stateMachine.ChangeState(enemy.shootState);
                return;
            }
        }

        // Jump Logic
        if (enemy.canJump && enemy.target.position.y > enemy.transform.position.y + enemy.jumpHeightThreshold)
        {
             if (Time.time > enemy.lastJumpTime + enemy.jumpCooldown)
             {
                 enemy.lastJumpTime = Time.time;
                 stateMachine.ChangeState(enemy.jumpState);
                 return;
             }
        }


        // Movement Logic
        // Determine move direction
        float moveDirection = enemy.target.position.x > enemy.transform.position.x ? 1 : -1;
        
        // Edge Detection Fix: Check if ground is ahead
        bool groundAhead = true;
        bool wallAhead = false;

        // Dynamic Offset based on Collider size
        Collider2D col = enemy.GetComponent<Collider2D>();
        float checkOffsetX = (col != null) ? col.bounds.extents.x + 0.2f : 0.6f;
        
        Vector2 origin = (Vector2)enemy.transform.position;
        Vector2 forwardCheckPos = origin + new Vector2(moveDirection * checkOffsetX, 0);
        Vector2 groundCheckPos = forwardCheckPos; // Check ground directly below the forward point
        
        // 1. Ground Check (Down from forward position)
        // Safety: If user forgot to set Ground Layer, assume Ground covers everything to prevent stuck.
        if (enemy.groundLayer.value != 0)
        {
            RaycastHit2D hitGround = Physics2D.Raycast(groundCheckPos, Vector2.down, 2.0f, enemy.groundLayer);
            Debug.DrawLine(groundCheckPos, groundCheckPos + Vector2.down * 2.0f, Color.yellow); // VISUAL DEBUG GROUND
            
            if (hitGround.collider == null)
            {
                groundAhead = false;
            }
        }
        else
        {
            // Fallback: No layer set -> Assume ground exists so we don't get stuck.
            groundAhead = true;
        }

        // 2. Wall Check (Horizontal from center to forward)
        float wallCheckDist = checkOffsetX + 0.2f;
        RaycastHit2D hitWall = Physics2D.Raycast(origin, Vector2.right * moveDirection, wallCheckDist, enemy.groundLayer);
        Debug.DrawLine(origin, origin + (Vector2.right * moveDirection * wallCheckDist), Color.magenta); // VISUAL DEBUG WALL

        if (hitWall.collider != null && !hitWall.collider.isTrigger)
        {
             if (hitWall.collider.gameObject != enemy.gameObject)
             {
                 wallAhead = true;
             }
        }

        if (xDist > enemy.attackDistance)
        {
            float targetX = enemy.target.position.x;
            
            // Constrain by Patrol Bounds if not chasing indefinitely
            if (!enemy.canChase && enemy.canPatrol && enemy.patrolPoints.Length > 0)
            {
                if (targetX < enemy.minPatrolX) targetX = enemy.minPatrolX;
                if (targetX > enemy.maxPatrolX) targetX = enemy.maxPatrolX;
            }

            // EDGE CHECK & WALL CHECK
            bool blocked = (!groundAhead || wallAhead);
            
            // DEBUG MOVEMENT
            Debug.Log($"[Battle] Blocked:{blocked} (Ground:{groundAhead}, Wall:{wallAhead}) | Chase:{enemy.canChase} | Jump:{enemy.canJump}");

            // If blocked, we stop. BUT:
            // 1. If we can Jump and there is a wall, we Jump (handled above).
            // 2. If we are blocked by edge (no ground) and cant jump, we stop.
            
            if (blocked && !enemy.canJump)
            {
                Debug.Log($"[Battle] Stopping due to blocked path (Ground:{groundAhead}, Wall:{wallAhead}) and cannot jump.");
                // Only stop if we are actually trying to move into the danger zone
                // i.e., moving towards the edge/wall. 
                // The check was done in 'moveDirection', so yes.
                enemy.rb.linearVelocity = new Vector2(0, enemy.rb.linearVelocity.y);
            }
            else
            {
                 // Jump Logic Override for Walls
                 if (wallAhead && enemy.canJump && Time.time > enemy.lastJumpTime + enemy.jumpCooldown)
                 {
                     enemy.lastJumpTime = Time.time;
                     stateMachine.ChangeState(enemy.jumpState);
                     return;
                 }

                 // Movement
                 float finalDir = targetX > enemy.transform.position.x ? 1 : -1;
                 enemy.rb.linearVelocity = new Vector2(finalDir * enemy.chaseSpeed, enemy.rb.linearVelocity.y);
            }
        }
        else
        {
             // In Attack Range
             enemy.rb.linearVelocity = new Vector2(0, enemy.rb.linearVelocity.y);
        }
    }
}
