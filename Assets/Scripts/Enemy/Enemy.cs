using UnityEngine;
using System.Collections.Generic;

public class Enemy : CombatEntity
{
    #region Settings
    [Header("Behavior Flags")]
    public bool canPatrol;
    public bool canChase; 
    public bool canMelee;
    public bool canShoot;
    public bool canJump;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float chaseSpeed = 5f;
    public float idleTime = 2f;
    public float patrolPointThreshold = 0.5f;

    [Header("Jump Settings")]
    public float jumpForce = 10f;
    public float jumpHeightThreshold = 2f; 
    public float jumpCooldown = 2f;
    public float lastJumpTime;

    [Header("Combat Settings")]
    public Transform attackCheck;
    public float attackRange = 0.5f;
    public Vector2 attackKnockback = new Vector2(3f, 2f);
    public float collisionDamage = 5f; 
    public float attackDamage = 10f;
    public float attackDuration = 0.5f; 
    public float startAttackDelay = 0.1f; 
    public float attackCooldown = 1.5f;
    public LayerMask targetLayer;

    
    public float aggroRange = 6f;
    public float attackDistance = 1.5f; 
    
    
    

    [Header("Shooting Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public GameObject muzzleFlashPrefab1;
    public GameObject muzzleFlashPrefab2;
    public float shootDistance = 5f;
    public float shootCooldown = 1.5f;
    [HideInInspector] public float lastShootTime;
    [Header("Patrol")]
    public Transform[] patrolPoints;
    
    [Header("Physics Settings")]
    public LayerMask groundLayer;
    #endregion

    [Header("Visual Effects")]
    public GameObject attackNotification;

    #region Components & Variables
    public Animator anim;
    
    public EnemyStateMachine stateMachine { get; private set; }

    public Transform target; 
    public int currentPatrolIndex;
    public float lastAttackTime;
    
    
    [HideInInspector] public float minPatrolX;
    [HideInInspector] public float maxPatrolX;
    #endregion

    #region States
    public EnemyIdleState idleState { get; private set; }
    public EnemyMoveState moveState { get; private set; }
    public EnemyBattleState battleState { get; private set; }
    public EnemyAttackState attackState { get; private set; }
    public EnemyShootState shootState { get; private set; }
    public EnemyJumpState jumpState { get; private set; }
    public EnemyDeadState deadState { get; private set; }
    #endregion

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new EnemyStateMachine();
        anim = GetComponentInChildren<Animator>();

        idleState = new EnemyIdleState(this, stateMachine, "isIdle");
        moveState = new EnemyMoveState(this, stateMachine, "isMoving");
        battleState = new EnemyBattleState(this, stateMachine, "isBattle");
        attackState = new EnemyAttackState(this, stateMachine, "isAttacking");
        shootState = new EnemyShootState(this, stateMachine, "isShooting");
        deadState = new EnemyDeadState(this, stateMachine, "isDead");
        jumpState = new EnemyJumpState(this, stateMachine, "isJumping");
    }

    private void Start()
    {
        if (stats != null) stats.currentHealth = stats.maxHealth;
        CalculatePatrolBounds();
        stateMachine.Initialize(idleState);

        if (attackNotification != null) attackNotification.SetActive(false);
        
        // Fix: Prevent player sticking to enemy head
        if (rb != null) rb.sharedMaterial = new PhysicsMaterial2D { friction = 0, bounciness = 0 };
        if (GetComponent<Collider2D>() != null) GetComponent<Collider2D>().sharedMaterial = new PhysicsMaterial2D { friction = 0, bounciness = 0 };
    }
    
    public void CalculatePatrolBounds()
    {
        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            minPatrolX = float.MinValue;
            maxPatrolX = float.MaxValue;
            return;
        }

        minPatrolX = patrolPoints[0].position.x;
        maxPatrolX = patrolPoints[0].position.x;

        foreach (Transform t in patrolPoints)
        {
            if (t == null) continue;
            if (t.position.x < minPatrolX) minPatrolX = t.position.x;
            if (t.position.x > maxPatrolX) maxPatrolX = t.position.x;
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision) => CheckTouchDamage(collision.gameObject);
    private void OnTriggerEnter2D(Collider2D collision) => CheckTouchDamage(collision.gameObject);

    private void CheckTouchDamage(GameObject targetObj)
    {
        
        if (((1 << targetObj.layer) & targetLayer) != 0)
        {
             IDamageable d = targetObj.GetComponent<IDamageable>();
             if (d != null)
             {
                 Vector2 dir = (targetObj.transform.position - transform.position).normalized;
                 
                 
                 d.Damage(collisionDamage, dir * attackKnockback.x);
             }
        }
    }

    private void Update()
    {
        if (stateMachine.currentState == null) return; // Safety check
        if (stats.IsDead && stateMachine.currentState != deadState)
            return; 

        stateMachine.currentState.Update();
        UpdateAttackNotification();
    }

    private void UpdateAttackNotification()
    {
        if (attackNotification == null) return;

        bool isAggro = stateMachine.currentState == battleState ||
                       stateMachine.currentState == attackState ||
                       stateMachine.currentState == shootState ||
                       stateMachine.currentState == jumpState;

        if (attackNotification.activeSelf != isAggro)
        {
            attackNotification.SetActive(isAggro);
        }
    }

    [Header("Death Settings")]
    public GameObject explosionPrefab;

    public override void Die()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddKill();
        }
        
        // Disable physics/logic immediately
        stateMachine.ChangeState(deadState); // Plays "isDead" anim
        StartCoroutine(DieSequence());
    }

    private System.Collections.IEnumerator DieSequence()
    {
        // Wait 0.2s for the animation to play
        yield return new WaitForSeconds(0.2f);

        // Spawn Explosion
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            // MuzzleFlash script on prefab handles its own destruction
        }

        // Destroy Enemy
        Destroy(gameObject);
    }

    public void Flip()
    {
        if (target == null) return;
        
        // Only face target if chasing or attacking/shooting
        // But if patrolling and NOT chasing, face patrol point
        Vector3 direction = target.position - transform.position;
        if (stateMachine.currentState == moveState && !canChase && canPatrol && patrolPoints.Length > 0)
        {
             direction = patrolPoints[currentPatrolIndex].position - transform.position;
        }

        if (direction.x > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (direction.x < 0) transform.localScale = new Vector3(-1, 1, 1);
    }

    public bool CheckPlayerDetected()
    {
        // Fix: Use Box Overlap or check X distance mostly
        // Use OverlapBox with size (aggroRange * 2, 2f) to detect mainly horizontal
        Vector2 size = new Vector2(aggroRange * 2, 4f); // Height 4f to cover some verticality
        Collider2D hit = Physics2D.OverlapBox(transform.position, size, 0f, targetLayer);
        
        if (hit != null)
        {
            // Optional: Raycast check for Line of Sight if needed, but for now just box
            target = hit.transform;
            // DEBUG: Check what we hit
            Debug.Log($"[Enemy {gameObject.name}] Aggro HIT: {hit.name} (Layer: {LayerMask.LayerToName(hit.gameObject.layer)})");
            return true;
        }
        return false;
    }

    private void OnDrawGizmosSelected()
    {
         Gizmos.color = Color.red;
         // Draw Box for Aggro
         Gizmos.DrawWireCube(transform.position, new Vector3(aggroRange * 2, 4f, 1));
         
         Gizmos.color = Color.yellow;
         Gizmos.DrawWireSphere(transform.position, attackDistance);
         if (attackCheck != null)
         {
             Gizmos.color = Color.red; 
             Gizmos.DrawWireSphere(attackCheck.position, attackRange);
         }
    }
}
