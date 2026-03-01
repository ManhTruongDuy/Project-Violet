using UnityEngine;
using UnityEngine.InputSystem;

public class Player : CombatEntity
{
    #region State Machine Variables
    public PlayerStateMachine stateMachine { get; private set; }

    public PlayerIdleState idleState { get; private set; }
    public PlayerWalkState walkState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerSlideState slideState { get; private set; }
    public PlayerDashState dashState { get; private set; }
    public PlayerAttackState attackState { get; private set; }
    public PlayerShootState shootState { get; private set; }
    public PlayerSummonState summonState { get; private set; }
    public PlayerDeathState deathState { get; private set; }
    #endregion

    [Header("Components")]
    public PlayerInput playerInput;
    public Animator anim;
    public CapsuleCollider2D playerCollider;
    public PlayerAudio playerAudio;


    [Header("Movement Variables")]
    public float speed;
    public float jumpForce;
    public float jumpCutMultiplier = 0.5f;

    [Header("Gravity Settings")]
    public float normalGravity = 6f;
    public float jumpGravity = 4f;
    public float fallGravity = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.5f;
    public LayerMask groundLayer;
    public bool isGrounded;

    [Header("Combat Settings")]
    public Transform attackCheck;
    public float attackRange = 0.5f;
    public Vector2 attackKnockback = new Vector2(3f, 2f);
    public float attackDamage = 10f;
    public LayerMask enemyLayer;

    [Header("Shooting Settings")]
    public Projectile projectilePrefab;
    public Transform firePoint;
    public GameObject muzzleFlashPrefab1;
    public GameObject muzzleFlashPrefab2;
    public float shootCooldown = 0.2f;
    private float shootTimer;

    [Header("Slide Settings")]
    public float slideSpeed;
    public float slideDuration;
    public float slideStopDuration;
    public float slideTimer;
    public float slideStopTimer;
    public bool isSliding;
    public bool slideInputLocked;

    [Header("Dash Settings")]
    public float dashSpeed;
    public float dashDuration;
    public float dashCooldown;
    public float dashTimer;
    public float dashCooldownTimer;
    public bool isDashing;

    [Header("After Image (No Prefab)")]
    public float afterImageRate = 0.05f;
    public float afterImageTimer;
    public Color afterImageColor = new Color(0.5f, 0.5f, 1f, 0.5f);

    [Header("Collider Settings")]
    public float slideHeight;
    public Vector2 slideOffset;
    public float normalHeight;
    public Vector2 normalOffset;

    [Header("Input Tracking")]
    public Vector2 moveInput;
    public bool jumpPressed;
    public bool jumpReleased;
    public int facingDirection = 1;

    public bool isBusy = false;
    
    [Header("Interaction")]
    public GameObject interactionIcon;
    public GameObject obtainedItemDisplay; // The object to show when getting item
    private IInteractable currentInteractable;

    private void Awake()
    {
        base.Awake(); // Call CombatEntity Awake
        
        playerAudio = GetComponent<PlayerAudio>();
        if (playerAudio == null) playerAudio = GetComponentInChildren<PlayerAudio>();

        stateMachine = new PlayerStateMachine();

        idleState = new PlayerIdleState(this, stateMachine, "isIdle");
        walkState = new PlayerWalkState(this, stateMachine, "isWalking");
        jumpState = new PlayerJumpState(this, stateMachine, "isJumping");
        slideState = new PlayerSlideState(this, stateMachine, "isSliding");
        dashState = new PlayerDashState(this, stateMachine, "isDashing");
        attackState = new PlayerAttackState(this, stateMachine, "isAttacking");
        shootState = new PlayerShootState(this, stateMachine, "isShooting");
        summonState = new PlayerSummonState(this, stateMachine, "isSummoning");
        deathState = new PlayerDeathState(this, stateMachine, "isDead");
    }

    private void Start()
    {
        rb.gravityScale = normalGravity;
        normalHeight = playerCollider.size.y;
        normalOffset = playerCollider.offset;


        if (ScoreManager.Instance != null && !ScoreManager.Instance.shouldPlaySummon)
        {
            stateMachine.Initialize(idleState);
        }
        else
        {
            stateMachine.Initialize(summonState); 
        }
        
        if (interactionIcon != null) interactionIcon.SetActive(false);
        if (obtainedItemDisplay != null) obtainedItemDisplay.SetActive(false);

        if (stats != null)
        {
            stats.maxHealth = 100;
            stats.maxStamina = 100;

            // Only reset health if NO saved data exists (savedHealth == -1)
            if (ScoreManager.Instance != null && ScoreManager.Instance.savedHealth == -1)
            {
                stats.currentHealth = 100;
            }
            // Else: Leave it alone, PlayerSessionHandler will set it to savedHealth
        }
    }
    
    public void SetInteractionTarget(IInteractable target)
    {
        currentInteractable = target;
    }

    private void Update()
    {

        if (stateMachine.currentState == deathState || stateMachine.currentState == summonState)
        {
            stateMachine.currentState.Update();
            return; 
        }

        Flip();
        HandleDashTimers(); 
        if (dashCooldownTimer > 0) dashCooldownTimer -= Time.deltaTime;
        if (shootTimer > 0) shootTimer -= Time.deltaTime;

        stateMachine.currentState.Update();
        
        anim.SetBool("isGrounded", isGrounded);
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    private void FixedUpdate()
    {
        CheckGrounded();
        ApplyVariableGravity();
        
        stateMachine.currentState.PhysicsUpdate();
    }

    public void SetVelocity(float xVelocity, float yVelocity)
    {
        rb.linearVelocity = new Vector2(xVelocity, yVelocity);
    }

    public void AnimationTrigger()
    {
        stateMachine.currentState.AnimationFinishTrigger();
    }

    private void HandleDashTimers()
    {
    }

    public void CreateAfterImage()
    {
        GameObject ghost = new GameObject("AfterImage");
        ghost.transform.position = transform.position;
        ghost.transform.localScale = transform.localScale;
        ghost.transform.rotation = transform.rotation;

        SpriteRenderer ghostSR = ghost.AddComponent<SpriteRenderer>();
        ghostSR.sprite = sr.sprite;
        ghostSR.color = afterImageColor;
        ghostSR.sortingOrder = sr.sortingOrder - 1;
        

        AfterImage aiScript = ghost.AddComponent<AfterImage>();
        aiScript.Init(sr, 3f);

        StartCoroutine(FadeAfterImage(ghostSR));
    }

    private System.Collections.IEnumerator FadeAfterImage(SpriteRenderer ghostSR)
    {
        float fadeSpeed = 3f;
        while (ghostSR != null && ghostSR.color.a > 0)
        {
            Color c = ghostSR.color;
            c.a -= Time.deltaTime * fadeSpeed;
            ghostSR.color = c;
            yield return null;
        }
    }

    private void ApplyVariableGravity()
    {
        if (stateMachine.currentState == dashState)
        {
            rb.gravityScale = 0;
            return;
        }

        if (rb.linearVelocity.y < -0.1f) rb.gravityScale = fallGravity;
        else if (rb.linearVelocity.y > 0.1f) rb.gravityScale = jumpGravity;
        else rb.gravityScale = normalGravity;
    }

    private void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    public void OnMove(InputValue value)
    {
        if (stateMachine.currentState == deathState || stateMachine.currentState == summonState) return;
        Vector2 input = value.Get<Vector2>();
        
        // Check Interaction (W key / Up)
        if (input.y > 0.5f && currentInteractable != null)
        {
            // Only trigger if we weren't already holding it? 
            // Or just trigger once. Using moveInput usually streams values.
            // But Interact usually happens once.
            // To prevent spamming, maybe check if it was already pressed?
            // For now, let's rely on the fact that calling Interact() multiple times on Chest checks `isOpen`.
            currentInteractable.Interact(this);
        }
        
        moveInput = input;
    }

    public void OnJump(InputValue value)
    {
        if (stateMachine.currentState == deathState || stateMachine.currentState == summonState) return;
        if (value.isPressed) 
        { 
            jumpPressed = true; 
            jumpReleased = false; 
        }
        else 
        { 
            jumpReleased = true; 
            jumpPressed = false; 
        }
    }

    public void OnDash(InputValue value)
    {
        if (stateMachine.currentState == deathState || stateMachine.currentState == summonState) return;
        if (value.isPressed && dashCooldownTimer <= 0 && stateMachine.currentState != slideState)
        {
             if (stateMachine.currentState != dashState && stateMachine.currentState != slideState)
             {
                 stateMachine.ChangeState(dashState);
             }
        }
    }

    public void OnAttack(InputValue value)
    {
        if (stateMachine.currentState == deathState || stateMachine.currentState == summonState) return;
        

        if (value.isPressed && !isBusy 
            && isGrounded 
            && stateMachine.currentState != slideState 
            && stateMachine.currentState != dashState 
            && stateMachine.currentState != jumpState)
        {
             stateMachine.ChangeState(attackState);
        }
    }

    public void OnShoot(InputValue value)
    {
        if (stateMachine.currentState == deathState || stateMachine.currentState == summonState) return;
        if (value.isPressed && shootTimer <= 0 && stateMachine.currentState != slideState && stateMachine.currentState != dashState && stateMachine.currentState != attackState)
        {
             stateMachine.ChangeState(shootState);
        }
    }



    private void Flip()
    {
        if (stateMachine.currentState == slideState || stateMachine.currentState == dashState) return;

        if (moveInput.x > 0.1f) facingDirection = 1;
        else if (moveInput.x < -0.1f) facingDirection = -1;
        transform.localScale = new Vector3(facingDirection, 1, 1);
    }
    
    public void CheckForSlideInput()
    {
         if (isGrounded && moveInput.y < -0.1f && stateMachine.currentState != slideState && stateMachine.currentState != dashState)
         {
              stateMachine.ChangeState(slideState);
         }
    }

    public override void Die()
    {
        if (playerAudio != null) playerAudio.PlayDie();
        stateMachine.ChangeState(deathState);
        Debug.Log("Player Died");
    }

    public override void Damage(float amount, Vector2 knockbackDir)
    {
        if (stateMachine.currentState == deathState) return; 
        
        if (playerAudio != null) playerAudio.PlayHurt();
        base.Damage(amount, knockbackDir);
        Debug.Log($"Player took {amount} dmg");
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
        if (attackCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(attackCheck.position, attackRange);
        }
    }
}
