using UnityEngine;

public class PlayerWalkState : PlayerState
{
    public PlayerWalkState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        if (player.playerAudio != null) player.playerAudio.ResetWalkTimer();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        
        if (player.playerAudio != null) player.playerAudio.PlayWalkStep();

        if (player.jumpPressed && player.isGrounded)
        {
            stateMachine.ChangeState(player.jumpState);
        }

        player.CheckForSlideInput();

        player.SetVelocity(player.moveInput.x * player.speed, player.rb.linearVelocity.y);

        if (player.moveInput.x == 0 && !player.isBusy)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
