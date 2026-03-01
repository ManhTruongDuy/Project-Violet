using UnityEngine;

public class PlayerMissionGoals : MonoBehaviour
{
    [Header("Debug Status")]
    [SerializeField] private float scoreProgress;
    [SerializeField] private float killProgress;
    [SerializeField] private float timeProgress;
    [SerializeField] private float coinProgress;
    [SerializeField] private float crystalProgress;
    public bool IsLevelComplete { get; private set; }

    [SerializeField] private bool _debugIsLevelComplete; // For Inspector view

    private void Update()
    {
        if (ScoreManager.Instance == null) return;

        CalculateProgress();
        CheckCompletion();
    }

    private void CalculateProgress()
    {
        var sm = ScoreManager.Instance;

        scoreProgress = sm.targetScore > 0 ? Mathf.Clamp01((float)sm.currentScore / sm.targetScore) : 1f;
        killProgress = sm.targetKills > 0 ? Mathf.Clamp01((float)sm.enemiesKilled / sm.targetKills) : 1f;
        
        if (sm.targetTimeSeconds > 0)
        {
            timeProgress = Mathf.Clamp01(sm.currentLevelTime / sm.targetTimeSeconds);
        }
        else timeProgress = 1f;

        coinProgress = sm.targetCoins > 0 ? Mathf.Clamp01((float)sm.coinsCollected / sm.targetCoins) : 1f;
        crystalProgress = sm.targetCrystals > 0 ? Mathf.Clamp01((float)sm.crystalsCollected / sm.targetCrystals) : 1f;
    }

    private void CheckCompletion()
    {
        var sm = ScoreManager.Instance;
        bool requirementsMet = true;

        if (sm.currentScore < sm.targetScore) requirementsMet = false;
        if (sm.enemiesKilled < sm.targetKills) requirementsMet = false;
        if (sm.coinsCollected < sm.targetCoins) requirementsMet = false;
        if (sm.crystalsCollected < sm.targetCrystals) requirementsMet = false;


        
        IsLevelComplete = requirementsMet;
        _debugIsLevelComplete = IsLevelComplete;
    }


    public string GetGoalSummary()
    {
        var sm = ScoreManager.Instance;
        return $"Score: {sm.currentScore}/{sm.targetScore}\n" +
               $"Kills: {sm.enemiesKilled}/{sm.targetKills}\n" +
               $"Time: {sm.currentLevelTime:F1}/{sm.targetTimeSeconds:F1}\n" +
               $"Coins: {sm.coinsCollected}/{sm.targetCoins}\n" +
               $"Crystals: {sm.crystalsCollected}/{sm.targetCrystals}";
    }
}
