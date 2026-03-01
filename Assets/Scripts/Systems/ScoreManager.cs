using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    private static ScoreManager _instance;
    public static ScoreManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ScoreManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("ScoreManager");
                    _instance = go.AddComponent<ScoreManager>();
                    // Disable DontDestroyOnLoad for the auto-created one? 
                    // Usually we want it to persist.
                    Debug.Log("ScoreManager Auto-Created!");
                }
            }
            return _instance;
        }
    }

    [Header("Runtime Stats")]
    public int currentScore;
    public int coinsCollected;
    public int crystalsCollected;
    public int enemiesKilled;
    public float levelStartTime;
    public float currentLevelTime;

    [Header("Mission Targets (Persistent)")]
    public string currentLevelID; // e.g. "Level1", "Level2"
    public GameSaveData gameData;

    [Header("Transient Session Data (Between Scenes)")]
    public float savedHealth = -1; // -1 means use default/full
    public float savedStamina = -1;
    public string nextSpawnPointID = "";
    public bool shouldPlaySummon = true;

    public int targetScore = 1500;
    public int targetKills = 20;
    public float targetTimeSeconds = 120f;
    public int targetCoins = 50;
    public int targetCrystals = 5;

    public void SavePlayerStats(float health, float stamina)
    {
        savedHealth = health;
        savedStamina = stamina;
        Debug.Log($"[ScoreManager] Saved Persisted Stats: HP={savedHealth}, Stamina={savedStamina} (Frame: {Time.frameCount})");
    }

    public void SetNextSpawnPoint(string spawnID)
    {
        nextSpawnPointID = spawnID;
    }



    public void UpdateSessionData(string spawnID, float health, float stamina, bool playSummon)
    {
        nextSpawnPointID = spawnID;
        savedHealth = health;
        savedStamina = stamina;
        shouldPlaySummon = playSummon;
        Debug.Log($"Session Data Updated: Spawn={spawnID}, HP={health}, Stam={stamina}, PlaySummon={playSummon}");
    }

    public void ResetSession()
    {
        savedHealth = -1;
        savedStamina = -1;
        nextSpawnPointID = "";
        shouldPlaySummon = true;
        Debug.Log("Session Data Reset.");
    }


    public void SetLevelTargets(int score, int kills, float time, int coins, int crystals)
    {
        targetScore = score;
        targetKills = kills;
        targetTimeSeconds = time;
        targetCoins = coins;
        targetCrystals = crystals;
        Debug.Log($"ScoreManager Targets Updated: Score={score}, Kills={kills}, Time={time}");
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            LoadData();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // Reset Level Stats on Start? 
        // Or call ResetStats() explicitly when level loads
        ResetLevelStats();
    }

    private void Update()
    {
        currentLevelTime = Time.time - levelStartTime;
    }

    public void ResetLevelStats()
    {
        currentScore = 0;
        coinsCollected = 0;
        crystalsCollected = 0;
        enemiesKilled = 0;
        levelStartTime = Time.time;
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
    }

    public void AddCoin(int amount)
    {
        coinsCollected += amount;
        if (gameData != null) gameData.globalTotalCoins += amount;
    }

    public void AddCrystal(int amount)
    {
        crystalsCollected += amount;
        if (gameData != null) gameData.globalTotalCrystals += amount;
    }

    public void AddKill()
    {
        enemiesKilled++;
        AddScore(Random.Range(20, 51)); // 20-50 points per kill
    }

    public void SaveLevelData(string sceneName, float completionPercent, string rank)
    {
        if (gameData == null) return;

        // Use currentLevelID if set, otherwise fallback to sceneName
        string saveKey = !string.IsNullOrEmpty(currentLevelID) ? currentLevelID : sceneName;

        // Find existing level data or create new
        LevelData lvl = gameData.levels.Find(l => l.levelName == saveKey);
        if (lvl == null)
        {
            lvl = new LevelData(saveKey);
            gameData.levels.Add(lvl);
        }

        // Always update or only if better? 
        // User asked for specific JSON format, usually implies "Save what I just did".
        // But for a game progress file, we usually want "Best Result".
        // I will save the BEST Score/Percent, but overwrite the others to current run? 
        // Let's adopt a "Save Current Run if it's a completion" or just "Save Highscore".
        // Given user asked for "Level: { ... }", let's update all fields to reflect the LATEST Successful run or Highscore run.
        
        // Always update LAST RUN
        lvl.lastRun.totalScore = currentScore;
        lvl.lastRun.timeLapse = currentLevelTime;
        lvl.lastRun.totalCoins = coinsCollected;
        lvl.lastRun.totalCrystals = crystalsCollected;
        lvl.lastRun.percentTarget = completionPercent;
        lvl.lastRun.rating = rank;

        // Update BEST RUN if score is higher OR if never completed before
        // Note: You might want to check Rating or Timer as tie-breaker, but Score is standard.
        if (currentScore > lvl.bestRun.totalScore || !lvl.isComplete)
        {
            lvl.bestRun.totalScore = currentScore;
            lvl.bestRun.timeLapse = currentLevelTime;
            lvl.bestRun.totalCoins = coinsCollected;
            lvl.bestRun.totalCrystals = crystalsCollected;
            lvl.bestRun.percentTarget = completionPercent;
            lvl.bestRun.rating = rank;
        }

        lvl.isComplete = true; // Mark as complete since we reached the goal

        SaveSystem.SaveGame(gameData);
        Debug.Log($"Level Data Saved for {saveKey}: LastScore={lvl.lastRun.totalScore}, BestScore={lvl.bestRun.totalScore}");
    }

    private void LoadData()
    {
        gameData = SaveSystem.LoadGame();
    }
    
    // Debug
    private void OnApplicationQuit()
    {
        if (gameData != null) SaveSystem.SaveGame(gameData);
    }
}
