using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelCompleteUI : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI levelNameText;
    public TextMeshProUGUI rankText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI killsText;
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI crystalsText;
    
    [Header("Navigation")]
    public string mainMenuScene = "MainMenu";
    public string nextLevelScene = "Level_02"; 

    private void Start()
    {
        ShowResults();
    }

    public void ShowResults()
    {
        if (ScoreManager.Instance == null)
        {
            Debug.LogError("ScoreManager not found!");
            return;
        }

        var sm = ScoreManager.Instance;
        
        string key = sm.currentLevelID;
        if (string.IsNullOrEmpty(key)) key = "Level1"; 

        LevelData lvl = null;
        if (sm.gameData != null && sm.gameData.levels != null)
        {
            lvl = sm.gameData.levels.Find(l => l.levelName == key);
        }

        if (lvl == null || lvl.lastRun == null)
        {
            Debug.LogWarning($"No Save Data found for level: {key}");
            return;
        }

        if (levelNameText != null) levelNameText.text = $"LEVEL COMPLETED: {key}";
        if (rankText != null) rankText.text = lvl.lastRun.rating;
        

        if (scoreText != null) scoreText.text = $" {ToSpriteText(lvl.lastRun.totalScore)}";
        if (timeText != null) timeText.text = $"{ToSpriteText(FormatTime(lvl.lastRun.timeLapse))}";
        if (killsText != null) killsText.text = $"{ToSpriteText(sm.enemiesKilled)}"; 
        if (coinsText != null) coinsText.text = $"{ToSpriteText(lvl.lastRun.totalCoins)}";
        if (crystalsText != null) crystalsText.text = $"{ToSpriteText(lvl.lastRun.totalCrystals)}";
    }

    private string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60F);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60F);

        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private string ToSpriteText(int value)
    {
        return ToSpriteText(value.ToString());
    }

    private string ToSpriteText(string input)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        foreach (char c in input)
        {
            if (char.IsDigit(c))
            {
                int digit = c - '0';
                sb.Append($"<sprite index={digit}>");
            }
            else if (c == ':')
            {
                sb.Append("<sprite index=10>");
            }
            else
            {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }

    public void OnMainMenuButton()
    {
        SceneManager.LoadScene(mainMenuScene);
    }

    public void OnNextLevelButton()
    {
        if (!string.IsNullOrEmpty(nextLevelScene))
        {
            SceneManager.LoadScene(nextLevelScene);
        }
    }
}
