using UnityEngine;

public class PlayerDashState : PlayerState
{
    public PlayerDashState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.dashTimer = player.dashDuration;
        player.dashCooldownTimer = player.dashCooldown;
        if (player.playerAudio != null) player.playerAudio.PlayDash();
        
        int enemyLayerIndex = (int)Mathf.Log(player.enemyLayer.value, 2);
        if (enemyLayerIndex > 0 && enemyLayerIndex < 32)
        {
             Physics2D.IgnoreLayerCollision(player.gameObject.layer, enemyLayerIndex, true);
        }
    }

    public override void Exit()
    {
        base.Exit();
        player.SetVelocity(0, player.rb.linearVelocity.y);
        
        int enemyLayerIndex = (int)Mathf.Log(player.enemyLayer.value, 2);
         if (enemyLayerIndex > 0 && enemyLayerIndex < 32)
        {
             Physics2D.IgnoreLayerCollision(player.gameObject.layer, enemyLayerIndex, false);
        }
    }

    public override void Update()
    {
        base.Update();
        player.dashTimer -= Time.deltaTime;
        player.SetVelocity(player.dashSpeed * player.facingDirection, 0);

        player.afterImageTimer -= Time.deltaTime;
        if (player.afterImageTimer <= 0)
        {
            player.CreateAfterImage();
            player.afterImageTimer = player.afterImageRate;
        }

        if (player.dashTimer <= 0)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}
