using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIButtonSound : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    [Header("Custom Sounds (Optional)")]
    public AudioClip customHoverSound;
    public AudioClip customClickSound;

    private Button btn;

    private void Awake()
    {
        btn = GetComponent<Button>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (btn != null && !btn.interactable) return;
        
        if (AudioManager.Instance != null)
        {
            if (customHoverSound != null) AudioManager.Instance.PlaySFX(customHoverSound);
            else AudioManager.Instance.PlayHover();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (btn != null && !btn.interactable) return;

        if (AudioManager.Instance != null)
        {
            if (customClickSound != null) AudioManager.Instance.PlaySFX(customClickSound);
            else AudioManager.Instance.PlayClick();
        }
    }
}
