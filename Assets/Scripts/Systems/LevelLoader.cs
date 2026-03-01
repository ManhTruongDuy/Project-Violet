using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader Instance;

    [Header("UI References")]
    public CanvasGroup fadeOverlay; // Assign a UI Panel (Black) with CanvasGroup here

    [Header("Settings")]
    public float fadeDuration = 1f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // Fade In on start
        if (fadeOverlay != null)
        {
            StartCoroutine(Fade(1f, 0f));
        }
    }

    public void LoadLevel(string sceneName)
    {
        StartCoroutine(LoadRoutine(sceneName));
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        // 1. Fade Out (Alpha 0 -> 1)
        if (fadeOverlay != null)
        {
            yield return StartCoroutine(Fade(0f, 1f));
        }

        // 2. Load Scene
        SceneManager.LoadScene(sceneName);

        // 3. Fade In (Alpha 1 -> 0) will happen in Start() of the new scene instance
        // BUT since this object is DontDestroyOnLoad, it persists. 
        // We need to re-trigger Fade In manually or rely on the fact that the overlay persists.
        
        // Wait for scene to load
        yield return null; 

        // 4. Fade In (Alpha 1 -> 0)
        if (fadeOverlay != null)
        {
            yield return StartCoroutine(Fade(1f, 0f));
        }
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;
        fadeOverlay.alpha = startAlpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeOverlay.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / fadeDuration);
            yield return null;
        }

        fadeOverlay.alpha = endAlpha;
    }
}
