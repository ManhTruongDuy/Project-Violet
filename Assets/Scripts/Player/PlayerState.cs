using UnityEngine;

public abstract class PlayerState
{
    protected PlayerStateMachine stateMachine;
    protected Player player;
    private string animBoolName;

    public PlayerState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName)
    {
        this.player = _player;
        this.stateMachine = _stateMachine;
        this.animBoolName = _animBoolName;
    }

    protected bool triggerCalled;
    protected float stateTimer;

    public virtual void Enter()
    {
        player.anim.SetBool(animBoolName, true);
        triggerCalled = false;
        stateTimer = 0;
    }

    public virtual void Exit()
    {
        player.anim.SetBool(animBoolName, false);
    }

    public virtual void Update()
    {
        stateTimer += Time.deltaTime;
        player.anim.SetFloat("yVelocity", player.rb.linearVelocity.y);
    }

    public virtual void PhysicsUpdate()
    {
    }

    public virtual void AnimationFinishTrigger()
    {
        triggerCalled = true;
    }
}
