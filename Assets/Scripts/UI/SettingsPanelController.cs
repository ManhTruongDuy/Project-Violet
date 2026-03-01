using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SettingsPanelController : MonoBehaviour
{
    [Header("UI Elements")]
    public RectTransform settingsPanel;
    public Button settingsButton;
    public Button closeButton; // Optional: button inside panel to close

    [Header("Animation Settings")]
    public float openX = 471f;
    public float closeX = 1430f;
    public float duration = 0.5f;

    private bool isOpen = false;
    private bool isAnimating = false;

    private void Start()
    {
        // Initial setup
        if (settingsPanel != null)
        {
            Vector2 pos = settingsPanel.anchoredPosition;
            pos.x = closeX;
            settingsPanel.anchoredPosition = pos;
        }

        // Auto-link buttons
        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(TogglePanel);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(ClosePanel);
        }
    }

    public void TogglePanel()
    {
        if (isAnimating) return;
        
        if (isOpen)
            ClosePanel();
        else
            OpenPanel();
    }

    public void OpenPanel()
    {
        if (isAnimating) return;
        StartCoroutine(MoveRoutine(openX));
        isOpen = true;
    }

    public void ClosePanel()
    {
        if (isAnimating) return;
        StartCoroutine(MoveRoutine(closeX));
        isOpen = false;
    }

    private IEnumerator MoveRoutine(float targetX)
    {
        isAnimating = true;

        Vector2 startPos = settingsPanel.anchoredPosition;
        Vector2 endPos = new Vector2(targetX, startPos.y);
        
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            // Smooth step for nicer ease-in-out
            t = t * t * (3f - 2f * t);

            settingsPanel.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            yield return null;
        }

        settingsPanel.anchoredPosition = endPos;
        isAnimating = false;
    }
}
