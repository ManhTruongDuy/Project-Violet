using UnityEngine;

public class PlayerJumpState : PlayerState
{
    public PlayerJumpState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.rb.linearVelocity = new Vector2(player.rb.linearVelocity.x, player.jumpForce);
        player.jumpPressed = false; 
        if (player.playerAudio != null) player.playerAudio.PlayJump();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (player.rb.linearVelocity.y > 0 && !UnityEngine.InputSystem.Keyboard.current.spaceKey.isPressed) 
        {
        }
        
        if (player.jumpReleased && player.rb.linearVelocity.y > 0)
        {
             player.rb.linearVelocity = new Vector2(player.rb.linearVelocity.x, player.rb.linearVelocity.y * player.jumpCutMultiplier);
             player.jumpReleased = false; 
        }

        if (player.moveInput.x != 0)
        {
            player.SetVelocity(player.moveInput.x * player.speed, player.rb.linearVelocity.y);
        }

        if (player.isGrounded && player.rb.linearVelocity.y <= 0.01f)
        {
             if (Mathf.Abs(player.moveInput.x) > 0.1f)
                 stateMachine.ChangeState(player.walkState);
             else
                 stateMachine.ChangeState(player.idleState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
