using UnityEngine;

public class SceneTransitionZone : MonoBehaviour
{
    [Header("Zone Settings")]
    public string targetSceneName;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (LevelLoader.Instance != null && !string.IsNullOrEmpty(targetSceneName))
            {
                // Save Player Stats
                Player p = collision.GetComponentInParent<Player>();
                if (p != null && ScoreManager.Instance != null)
                {
                    float hp = p.stats != null ? p.stats.currentHealth : -1;
                    float stam = p.stats != null ? p.stats.currentStamina : -1;
                    
                    Debug.Log($"[TransitionZone] Saving Stats: HP={hp}, Stamina={stam} before loading {targetSceneName}");
                    ScoreManager.Instance.SavePlayerStats(hp, stam); 
                }

                LevelLoader.Instance.LoadLevel(targetSceneName);
            }
            else
            {
                Debug.LogError("LevelLoader not found OR targetSceneName empty!");
            }
        }
    }
}
