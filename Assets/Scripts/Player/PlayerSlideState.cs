using UnityEngine;

public class PlayerSlideState : PlayerState
{
    public PlayerSlideState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.slideTimer = player.slideDuration;
        player.playerCollider.size = new Vector2(player.playerCollider.size.x, player.slideHeight);
        player.playerCollider.offset = player.slideOffset;
    }

    public override void Exit()
    {
        base.Exit();
        player.playerCollider.size = new Vector2(player.playerCollider.size.x, player.normalHeight);
        player.playerCollider.offset = player.normalOffset;
    }

    public override void Update()
    {
        base.Update();

        player.SetVelocity(player.slideSpeed * player.facingDirection, player.rb.linearVelocity.y);
        player.slideTimer -= Time.deltaTime;

        if (player.slideTimer <= 0)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}
