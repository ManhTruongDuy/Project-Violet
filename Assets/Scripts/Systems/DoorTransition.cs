using UnityEngine;

public class DoorTransition : MonoBehaviour
{
    [Header("Door Settings")]
    public string targetSceneName;
    public string targetSpawnPointID;
    public bool autoEnter = false;
    public bool playSummonAnim = false; // New Option

    private PlayerNotification currentNotif;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (autoEnter)
            {
                PerformTransition(collision.GetComponent<Player>());
            }
            else
            {
                currentNotif = collision.GetComponentInChildren<PlayerNotification>();
                if (currentNotif != null) currentNotif.ShowInteract(true);
            }
        }
    }

    private void Update()
    {
        // Distance Check (Replacement for OnTriggerExit)
        if (currentNotif != null)
        {
            float dist = Vector2.Distance(transform.position, currentNotif.transform.position);
            if (dist > 4.0f)
            {
                currentNotif.ShowInteract(false);
                currentNotif = null;
                return;
            }
        }

        if (currentNotif == null) return;

        bool pressed = false;
        if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.wKey.wasPressedThisFrame) pressed = true;
        else if (Input.GetKeyDown(KeyCode.W)) pressed = true;

        if (pressed)
        {
            // For manual entry, we get player from the notification hierarchy or find it
            var player = currentNotif.GetComponentInParent<Player>();
            PerformTransition(player);
        }
    }

    private void PerformTransition(Player player)
    {
        if (LevelLoader.Instance != null && !string.IsNullOrEmpty(targetSceneName))
        {
            // Save Session Data (HP, Stamina, SpawnID)
            if (player != null && ScoreManager.Instance != null)
            {
                float hp = player.stats != null ? player.stats.currentHealth : -1;
                float stam = player.stats != null ? player.stats.currentStamina : -1;
                
                // We update session data, including the decision to play summon anim or not
                ScoreManager.Instance.UpdateSessionData(targetSpawnPointID, hp, stam, playSummonAnim);
            }

            // Hide notification before leaving if it exists
            if (currentNotif != null) currentNotif.ShowInteract(false);
            
            LevelLoader.Instance.LoadLevel(targetSceneName);
            currentNotif = null; // Prevent double press
        }
        else
        {
            Debug.LogError("DoorTransition: LevelLoader missing OR targetSceneName empty!");
        }
    }


}
