using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    public Animator anim;
    public bool isOpen;
    [Header("Reward Settings")]
    public int crystalAmount = 1;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isOpen) return;
        
        Player p = collision.GetComponent<Player>();
        if (p != null)
        {
            p.SetInteractionTarget(this);
            OnEnterRange(p);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Player p = collision.GetComponent<Player>();
        if (p != null)
        {
            p.SetInteractionTarget(null);
            OnExitRange(p);
        }
    }

    [Header("Transition")]
    public CameraOpenTransition openTransition;

    public void Interact(Player player)
    {
        if (isOpen) return;
        
        isOpen = true;
        
        // 1. Trigger Transition (UI Hide/Show)
        if (openTransition != null)
        {
            openTransition.PlayOpenSequence();
        }

        // 2. Reposition Player (Snap or Smooth)
        // Adjust player position X to match Chest X
        // Keep Y same (assuming ground is flat or we just want to align horizontally)
        // User asked for "dịch chuyển vào giữa".
        // Also ensure direction faces the chest? Or faces Out? Usually faces Chest or Front.
        // Let's just Center X.
        
        // Disable Input momentarily to prevent sliding away during animation
        player.rb.linearVelocity = Vector2.zero; // Stop movement
        player.SetVelocity(0, 0);
        // We might want to set a "Busy" flag on player if it existed, or just rely on state.
        // Player script has "isBusy".
        player.isBusy = true;
        
        // Move Coroutine
        player.StartCoroutine(MovePlayerToCenter(player));

        // Play Chest Animation
        if (anim != null)
        {
             anim.SetBool("isOpening", true); 
        }

        // Play Player Animation
        if (player.anim != null)
        {
            player.anim.SetTrigger("isOpenCreate");
        }
        
        // Add Crystal Reward
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddCrystal(crystalAmount);
        }
        
        // Hide Icon immediately
        if (player.interactionIcon != null)
        {
            player.interactionIcon.SetActive(false);
        }
        
        // Clear target so we can't interact again interaction
        player.SetInteractionTarget(null);
        
        // Start detailed sequence
        player.StartCoroutine(ChestSequence(player));
    }
    
    private System.Collections.IEnumerator MovePlayerToCenter(Player player)
    {
        float duration = 0.2f;
        float elapsed = 0f;
        Vector3 startPos = player.transform.position;
        Vector3 targetPos = new Vector3(transform.position.x, player.transform.position.y, player.transform.position.z);
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            player.transform.position = Vector3.Lerp(startPos, targetPos, elapsed / duration);
            yield return null;
        }
        player.transform.position = targetPos;
    }

    private System.Collections.IEnumerator ChestSequence(Player player)
    {
        // Total Duration requested: 1.5s
        // Show Object at: 0.75s (Last 0.75s)
        
        // 1. Wait first 0.75s
        yield return new WaitForSeconds(0.75f);
        
        // 2. Show Item Object
        if (player.obtainedItemDisplay != null)
        {
            player.obtainedItemDisplay.SetActive(true);
        }
        
        // 3. Wait remaining 0.75s
        yield return new WaitForSeconds(0.75f);
        
        // 4. Finish
        // Hide Item Object
        if (player.obtainedItemDisplay != null)
        {
            player.obtainedItemDisplay.SetActive(false);
        }
        
        // Unlock Input
        player.isBusy = false;
    }

    public void OnEnterRange(Player player)
    {
        if (!isOpen && player.interactionIcon != null) 
            player.interactionIcon.SetActive(true);
    }

    public void OnExitRange(Player player)
    {
        if (player.interactionIcon != null) 
            player.interactionIcon.SetActive(false);
    }
}
