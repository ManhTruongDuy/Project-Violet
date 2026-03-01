using UnityEngine;

[DefaultExecutionOrder(10)]
public class PlayerSessionHandler : MonoBehaviour
{
    private Player player;
    private CharacterStats stats;

    private void Awake()
    {
        player = GetComponent<Player>();
        stats = GetComponent<CharacterStats>();
    }

    private void Start()
    {
        if (ScoreManager.Instance == null) return;

        string spawnID = ScoreManager.Instance.nextSpawnPointID;
        if (!string.IsNullOrEmpty(spawnID))
        {
            SceneSpawnPoint[] points = FindObjectsByType<SceneSpawnPoint>(FindObjectsSortMode.None);
            foreach (var p in points)
            {
                if (p.spawnID == spawnID)
                {
                    Debug.Log($"Found Spawn Point '{spawnID}'. Moving Player.");
                    transform.position = p.transform.position;
                    break;
                }
            }
        }


        if (stats != null)
        {
            if (ScoreManager.Instance.savedHealth > 0)
            {
                stats.currentHealth = ScoreManager.Instance.savedHealth;
                Debug.Log($"[SessionHandler] Restored HP: {stats.currentHealth}");
            }
             if (ScoreManager.Instance.savedStamina > 0)
             {
                 stats.currentStamina = ScoreManager.Instance.savedStamina;
                 Debug.Log($"[SessionHandler] Restored Stamina: {stats.currentStamina}");
             }

             // FORCE UI UPDATE manually because direct field assignment doesn't trigger events
             stats.OnHealthChanged?.Invoke();
        }

        bool playSummon = ScoreManager.Instance.shouldPlaySummon;

        if (!playSummon)
        {
             if (player.stateMachine.currentState == player.summonState)
             {
                 player.stateMachine.Initialize(player.idleState);
                 Debug.Log("Skipping Summon State (Requested by Session).");
             }
        }

        
 
    }
}
