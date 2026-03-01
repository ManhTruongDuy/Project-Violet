using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsButton : MonoBehaviour
{
    public enum AudioType { Music, SFX }
    public AudioType audioType;

    [Header("Icons")]
    public Sprite onSprite; // Sprite A (On)
    public Sprite offSprite; // Sprite B (Off)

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
        if (AudioManager.Instance == null) return;

        if (audioType == AudioType.Music)
        {
            AudioManager.Instance.ToggleMusic();
        }
        else
        {
            AudioManager.Instance.ToggleSFX();
        }

        UpdateVisual();
        
        // Optional: Play click sound immediately (even if just muted sfx, usually click sound plays before mute takes effect or purely for feedback)
        AudioManager.Instance.PlayClick();
    }

    public void UpdateVisual()
    {
        if (AudioManager.Instance == null) return;

        bool isMuted = (audioType == AudioType.Music) ? AudioManager.Instance.isMusicMuted : AudioManager.Instance.isSfxMuted;
        
        // Logic: Muted = Off Sprite, Unmuted = On Sprite
        if (targetImage != null)
        {
            targetImage.sprite = isMuted ? offSprite : onSprite;
        }
    }
}
