using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip attackSound;
    public AudioClip shootSound;
    public AudioClip jumpSound;
    public AudioClip dashSound;
    public AudioClip hurtSound;
    public AudioClip walkSound; // Footstep
    public AudioClip openChestSound; // Optional: Player reaction or chest sound
    public AudioClip dieSound;

    [Header("Settings")]
    public float walkStepInterval = 0.4f;
    private float walkTimer;

    // Helper to play via AudioManager
    private void Play(AudioClip clip)
    {
        if (clip != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(clip);
        }
    }

    public void PlayAttack() => Play(attackSound);
    public void PlayShoot() => Play(shootSound);
    public void PlayJump() => Play(jumpSound);
    public void PlayDash() => Play(dashSound);
    public void PlayHurt() => Play(hurtSound);
    public void PlayDie() => Play(dieSound);
    public void PlayOpenChest() => Play(openChestSound);

    // Call this from PlayerWalkState Update
    public void PlayWalkStep()
    {
        walkTimer -= Time.deltaTime;
        if (walkTimer <= 0)
        {
            Play(walkSound);
            walkTimer = walkStepInterval;
        }
    }

    public void ResetWalkTimer()
    {
        walkTimer = 0; // Play immediately on start walk
    }
}
