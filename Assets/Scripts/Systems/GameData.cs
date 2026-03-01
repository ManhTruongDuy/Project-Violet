using System;
using System.Collections.Generic;

[Serializable]

public class LevelRunData
{
    public float timeLapse;
    public int totalScore;
    public int totalCoins;
    public int totalCrystals;
    public float percentTarget;
    public string rating;
}

[Serializable]
public class LevelData
{
    public string levelName;       // Key
    public bool isComplete;        // "IsComplete"
    
    // Separate Records
    public LevelRunData lastRun;
    public LevelRunData bestRun;

    public LevelData(string name)
    {
        levelName = name;
        isComplete = false;
        lastRun = new LevelRunData { rating = "D" };
        bestRun = new LevelRunData { rating = "D" };
    }
}

[Serializable]
public class GameSaveData
{
    // Global Stats
    public int globalTotalCoins;
    public int globalTotalCrystals;
    
    // Level Stats
    public List<LevelData> levels;

    public GameSaveData()
    {
        globalTotalCoins = 0;
        globalTotalCrystals = 0;
        levels = new List<LevelData>();
    }
}
