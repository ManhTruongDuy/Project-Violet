using UnityEngine;

public class PlayerShootState : PlayerState
{
    private float shootTimer;
    private float shootDuration = 0.2f;

    public PlayerShootState(Player player, PlayerStateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(0, 0);
        shootTimer = shootDuration;
        if (player.playerAudio != null) player.playerAudio.PlayShoot();
        
        if (player.projectilePrefab != null && player.firePoint != null)
        {
            if (player.muzzleFlashPrefab1 != null) Object.Instantiate(player.muzzleFlashPrefab1, player.firePoint.position, Quaternion.identity);
            if (player.muzzleFlashPrefab2 != null) Object.Instantiate(player.muzzleFlashPrefab2, player.firePoint.position, Quaternion.identity);

            Projectile proj = Object.Instantiate(player.projectilePrefab, player.firePoint.position, Quaternion.identity);
            proj.Initialize(new Vector2(player.facingDirection, 0), "Player");
        }
    }

    public override void Update()
    {
        base.Update();
        player.SetVelocity(0, 0);
        shootTimer -= Time.deltaTime;

        if (shootTimer <= 0)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}
