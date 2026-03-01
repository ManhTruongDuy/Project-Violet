using UnityEngine;

public class LevelMissionSetup : MonoBehaviour
{
    [Header("Level Settings")]
    public string levelID = "Level_00"; // Unique ID for saving (e.g. Level1, Level2)
    public bool resetStatsOnStart = true;

    [Header("Mission Targets")]
    public int targetScore = 1500;
    public int targetKills = 20;
    public float targetTimeSeconds = 120f;
    public int targetCoins = 50;
    public int targetCrystals = 5;

    private void Start()
    {
        if (ScoreManager.Instance != null)
        {
            // Set the persistent Level ID for this run
            ScoreManager.Instance.currentLevelID = levelID;

            if (resetStatsOnStart)
            {
                ScoreManager.Instance.ResetLevelStats();
            }

            ScoreManager.Instance.SetLevelTargets(targetScore, targetKills, targetTimeSeconds, targetCoins, targetCrystals);
        }
        else
        {
            Debug.LogError("ScoreManager not found! Make sure it exists in the scene or is initialized.");
        }
    }
}
