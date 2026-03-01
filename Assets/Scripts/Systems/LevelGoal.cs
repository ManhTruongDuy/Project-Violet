using UnityEngine;

public class LevelGoal : MonoBehaviour
{
    [Header("Level Targets")]
    public int targetScore = 1000;      
    public int targetKills = 10;        
    public float targetTimeSeconds = 60f; 
    public int targetCoins = 0;
    public int targetCrystals = 0;

    private bool isCompleted = false;

    private PlayerNotification currentNotif;
    private PlayerMissionGoals currentGoals;

    private System.Collections.Generic.HashSet<Collider2D> activeColliders = new System.Collections.Generic.HashSet<Collider2D>();
    private Coroutine hideCoroutine;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCompleted) return;

        if (collision.CompareTag("Player"))
        {
            activeColliders.Add(collision);

            if (hideCoroutine != null)
            {
                StopCoroutine(hideCoroutine);
                hideCoroutine = null;
            }

            if (currentNotif == null)
            {
                currentNotif = collision.GetComponentInChildren<PlayerNotification>();
                currentGoals = collision.GetComponent<PlayerMissionGoals>();

                if (currentNotif != null) currentNotif.ShowInteract(true);
                // Debug.Log($"Entered LevelGoal: {collision.name}");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (isCompleted) return;

        if (collision.CompareTag("Player"))
        {
            if (activeColliders.Contains(collision))
            {
                activeColliders.Remove(collision);
            }

            if (activeColliders.Count == 0)
            {
                if (hideCoroutine != null) StopCoroutine(hideCoroutine);
                hideCoroutine = StartCoroutine(HideDelayRoutine());
            }
        }
    }

    private System.Collections.IEnumerator HideDelayRoutine()
    {
        yield return new WaitForSeconds(0.2f);
        
        if (activeColliders.Count == 0 && currentNotif != null)
        {
            currentNotif.ShowInteract(false);
            currentNotif = null;
            currentGoals = null;
        }
        hideCoroutine = null;
    }

    private void Update()
    {
        if (isCompleted) return;

        if (currentNotif == null) return;

        bool pressed = false;
        if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.wKey.wasPressedThisFrame) pressed = true;
        else if (Input.GetKeyDown(KeyCode.W)) pressed = true;

        if (pressed)
        {
            bool canPass = true;
            if (currentGoals != null && !currentGoals.IsLevelComplete) canPass = false;

            if (canPass)
            {
                if (currentNotif != null) currentNotif.PlayCompleteAnim();
                StartCoroutine(WaitAndFinish());
            }
            else
            {
                Debug.Log("Mission Incomplete! (Pressed W)");
                if (currentNotif != null) currentNotif.PlayIncompleteAnim();
            }
        }
    }

    private System.Collections.IEnumerator WaitAndFinish()
    {
        isCompleted = true; 
        if (currentNotif != null) currentNotif.ShowInteract(false); 
        
        yield return new WaitForSeconds(1.0f); 
        CompleteLevel();
    }

    [Header("Exit Settings")]
    public bool isFinalLevelGoal = true;
    public string nextSceneName;

    public void CompleteLevel()
    {
        // Allow tutorial to re-complete for testing
        if (isCompleted && !UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Contains("Tutorial") && !isFinalLevelGoal) 
        {
            // Debug.LogWarning("Already completed.");
            // return;
        }
        
        if (!isCompleted) isCompleted = true;

        if (ScoreManager.Instance == null) return;

        // If NOT final -> Go to next scene (Intermediate Goal)
        if (!isFinalLevelGoal)
        {
             Debug.Log($"Intermediate Goal Reached! Loading next scene: {nextSceneName}");
             if (!string.IsNullOrEmpty(nextSceneName))
             {
                 if (LevelLoader.Instance != null) LevelLoader.Instance.LoadLevel(nextSceneName);
                 else UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
             }
             return;
        }

        // FINAL GOAL -> Calculate Rank & Save
        var sm = ScoreManager.Instance;

        // Calculate Percentages
        float scorePercent = sm.targetScore > 0 ? Mathf.Clamp01((float)sm.currentScore / sm.targetScore) * 40f : 40f;
        float killPercent = sm.targetKills > 0 ? Mathf.Clamp01((float)sm.enemiesKilled / sm.targetKills) * 20f : 20f;
        
        float timeRatio = sm.currentLevelTime > 0 ? sm.targetTimeSeconds / sm.currentLevelTime : 0;
        float timePercent = Mathf.Clamp01(timeRatio) * 20f;

        float coinPercent = sm.targetCoins > 0 ? Mathf.Clamp01((float)sm.coinsCollected / sm.targetCoins) * 10f : 10f;
        float crystalPercent = sm.targetCrystals > 0 ? Mathf.Clamp01((float)sm.crystalsCollected / sm.targetCrystals) * 10f : 10f;

        float totalPercent = scorePercent + killPercent + timePercent + coinPercent + crystalPercent;

        // Calculate Rank
        string rank = "D";
        if (totalPercent >= 100) rank = "S+";
        else if (totalPercent >= 90) rank = "S";
        else if (totalPercent >= 80) rank = "A";
        else if (totalPercent >= 70) rank = "B";
        else if (totalPercent >= 60) rank = "C";
        
        Debug.Log($"Level Complete! Score: {sm.currentScore}, Rank: {rank}");

        sm.SaveLevelData(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name, totalPercent, rank);
        
        // Transition to Result Scene
        string resultScene = !string.IsNullOrEmpty(nextSceneName) ? nextSceneName : "ResultScene";
        
        Debug.Log($"Loading Result Scene: {resultScene}");
        if (LevelLoader.Instance != null) LevelLoader.Instance.LoadLevel(resultScene);
        else UnityEngine.SceneManagement.SceneManager.LoadScene(resultScene);
    }
}
