using UnityEngine;

public class PlayerDeathState : PlayerState
{
    public PlayerDeathState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(0, 0);
        player.rb.bodyType = RigidbodyType2D.Static; 
        player.playerCollider.enabled = false;
        

    }

    public override void Update()
    {
        base.Update();
        base.Update();
    }
}
