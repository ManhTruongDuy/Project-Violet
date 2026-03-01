using UnityEngine;
using UnityEngine.UI;

public class WindowModeButton : MonoBehaviour
{
    [Header("Icons")]
    [Tooltip("Icon displayed when in Fullscreen Mode")]
    public Sprite fullscreenSprite; 
    
    [Tooltip("Icon displayed when in Windowed Mode")]
    public Sprite windowedSprite; 

    private Image targetImage;
    private Button btn;

    private void Awake()
    {
        targetImage = GetComponent<Image>();
        btn = GetComponent<Button>();
        btn.onClick.AddListener(OnToggle);
    }

    private void Start()
    {
        UpdateVisual();
    }

    private void OnToggle()
    {
        // Toggle the state
        Screen.fullScreen = !Screen.fullScreen;

        // Play sound if Audio Manager exists
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClick();
        }

        // Delay visual update slightly to ensure Screen.fullScreen has updated (though typically next frame)
        // Or just update based on what we SET it to.
        UpdateVisual();
    }

    public void UpdateVisual()
    {
        // Note: Screen.fullScreen might not update instantly in same frame, 
        // but for UI feedback we usually assume it will match user intent.
        // Or we can check it in Update() if we want to be reactive to Alt+Enter.
        
        // Logic: 
        // If Fullscreen -> Show Fullscreen Icon (or maybe "Switch to Window" icon?)
        // Usually buttons show "What mode is currently ON" or "What will happen".
        // Request said: "toggle sprite is A, when off it is B".
        // So:
        // Fullscreen (ON) -> fullscreenSprite
        // Windowed (OFF) -> windowedSprite
        
        bool isFullscreen = Screen.fullScreen;
        
        // Note: When we just clicked, Screen.fullScreen might still be old value until next frame.
        // So relying on Update() might be smoother, or we invert the logic here based on toggle.
        // Let's rely on Start/Update for polling if external changes happen, 
        // but force update here based on what we expect.
    }

    private void Update()
    {
        // Poll for changes (e.g. user uses Alt+Enter or OS shortcuts)
        if (targetImage != null)
        {
             // If Fullscreen, show Fullscreen Sprite.
             // If Windowed, show Windowed Sprite.
            targetImage.sprite = Screen.fullScreen ? fullscreenSprite : windowedSprite;
        }
    }
}
