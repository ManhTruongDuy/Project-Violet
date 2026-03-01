using UnityEngine;

public class PlayerSummonState : PlayerState
{
    public PlayerSummonState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(0, 0);
        player.anim.Play("Summon");
    }

    public override void Update()
    {
        base.Update();
        player.SetVelocity(0, 0);


        
        if (player.anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1.0f)
        {
             stateMachine.ChangeState(player.idleState);
        }
    }
}
