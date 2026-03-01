using UnityEngine;
using TMPro;

public class GameHUD : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Drag the TextMeshPro text object for Score here")]
    public TextMeshProUGUI scoreText;

    [Tooltip("Drag the TextMeshPro text object for Timer here")]
    public TextMeshProUGUI timeText;

    [Tooltip("Drag the TextMeshPro text object for Crystals here")]
    public TextMeshProUGUI crystalText;

    // Cache values to avoid string allocation every frame if not changed
    private int lastScore = -1;
    private int lastCrystals = -1;
    private int lastSeconds = -1;

    private void Update()
    {
        if (ScoreManager.Instance == null) return;

        UpdateScoreUI();
        UpdateCrystalUI();
        UpdateTimeUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText == null) return;

        int currentScore = ScoreManager.Instance.currentScore;
        if (currentScore != lastScore)
        {
            scoreText.text = ToSpriteText(currentScore); 
            lastScore = currentScore;
        }
    }

    private void UpdateCrystalUI()
    {
        if (crystalText == null) return;

        int currentCrystals = ScoreManager.Instance.crystalsCollected;
        if (currentCrystals != lastCrystals)
        {
            crystalText.text = ToSpriteText(currentCrystals); 
            lastCrystals = currentCrystals;
        }
    }

    private void UpdateTimeUI()
    {
        if (timeText == null) return;

        // Update only when the second changes to save performance
        float t = ScoreManager.Instance.currentLevelTime;
        int currentSeconds = Mathf.FloorToInt(t);

        if (currentSeconds != lastSeconds)
        {
             string formattedTime = FormatTime(t);
             timeText.text = ToSpriteText(formattedTime);
             lastSeconds = currentSeconds;
        }
    }

    // --- Helpers ---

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
                sb.Append(c); // Keep other chars as is? Or ignore? keeping is safer.
            }
        }
        return sb.ToString();
    }
}
