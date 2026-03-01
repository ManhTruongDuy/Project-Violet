using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class CameraTransition : MonoBehaviour
{
    [Header("Dependencies")]
    public CharacterStats playerStats;
    public Image transitionMask;

    [Header("Settings")]
    public float transitionDuration = 2f;
    public string targetScene = "MainMenu";
    
    private bool isTransitioning = false;

    private void Start()
    {
        if (playerStats != null)
        {
            playerStats.OnDeath += TriggerDeathTransition;
        }

        if (transitionMask != null)
        {
            transitionMask.gameObject.SetActive(false);
            Color c = transitionMask.color;
            c.a = 0f;
            transitionMask.color = c;
        }
    }

    private void OnDestroy()
    {
        if (playerStats != null)
        {
            playerStats.OnDeath -= TriggerDeathTransition;
        }
    }

    public void TriggerDeathTransition()
    {
        if (isTransitioning) return;
        if (transitionMask == null) return;
        StartCoroutine(TransitionRoutine());
    }

    private IEnumerator TransitionRoutine()
    {
        isTransitioning = true;
        transitionMask.gameObject.SetActive(true);
        
        float timer = 0f;
        while (timer < transitionDuration)
        {
            timer += Time.deltaTime;
            float t = timer / transitionDuration;


            Color c = transitionMask.color;
            c.a = t;
            transitionMask.color = c;

            yield return null;
        }

        Color finalColor = transitionMask.color;
        finalColor.a = 1f;
        transitionMask.color = finalColor;
        
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(targetScene);
    }
}
