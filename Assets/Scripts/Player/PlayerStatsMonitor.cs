using UnityEngine;

public class PlayerStatsMonitor : MonoBehaviour
{
    [Header("Real-time Stats Check")]
    [Tooltip("Read-only view of current stats from ScoreManager")]
    public int CurrentScore;
    public int CoinsCollected;
    public int CrystalsCollected;
    public int EnemiesKilled;
    public float TimeElapsed;
    
    [Header("Global Save Data View")]
    public int TotalCoinsSaved;
    public int TotalCrystalsSaved;

    private ScoreManager scoreManager;

    private void Start()
    {
        scoreManager = ScoreManager.Instance;
        if (scoreManager == null)
        {
            Debug.LogWarning("ScoreManager not found! Make sure it exists in the scene or is initialized.");
        }
    }

    private void Update()
    {
        if (scoreManager == null)
        {
            scoreManager = ScoreManager.Instance;
            if (scoreManager == null) return;
        }

        CurrentScore = ScoreManager.Instance.currentScore;
        CoinsCollected = ScoreManager.Instance.coinsCollected;
        CrystalsCollected = ScoreManager.Instance.crystalsCollected;
        EnemiesKilled = ScoreManager.Instance.enemiesKilled;
        TimeElapsed = ScoreManager.Instance.currentLevelTime;

        if (ScoreManager.Instance.gameData != null)
        {
            TotalCoinsSaved = ScoreManager.Instance.gameData.globalTotalCoins;
            TotalCrystalsSaved = ScoreManager.Instance.gameData.globalTotalCrystals;
        }
    }
}
