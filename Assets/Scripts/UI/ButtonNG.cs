using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonHoverSprite : MonoBehaviour
{
    [Header("▼ Sprite khi hover")]
    [SerializeField] private Sprite hoverSprite;

    private Image buttonImage;
    private Sprite normalSprite;
    private Button button;
    private EventTrigger eventTrigger;

    void Awake()
    {
        buttonImage = GetComponent<Image>();
        button = GetComponent<Button>();

        // Tắt Button Transition
        if (button != null)
        {
            button.transition = Selectable.Transition.None;
        }

        // Lưu sprite gốc
        if (buttonImage != null)
        {
            normalSprite = buttonImage.sprite;
        }

        // Thêm EventTrigger
        SetupEventTrigger();
    }

    void SetupEventTrigger()
    {
        // Tạo hoặc lấy EventTrigger
        eventTrigger = GetComponent<EventTrigger>();
        if (eventTrigger == null)
        {
            eventTrigger = gameObject.AddComponent<EventTrigger>();
        }

        // Xóa events cũ
        eventTrigger.triggers.Clear();

        // Thêm PointerEnter
        EventTrigger.Entry enterEntry = new EventTrigger.Entry();
        enterEntry.eventID = EventTriggerType.PointerEnter;
        enterEntry.callback.AddListener((data) => { OnHoverEnter(); });
        eventTrigger.triggers.Add(enterEntry);

        // Thêm PointerExit
        EventTrigger.Entry exitEntry = new EventTrigger.Entry();
        exitEntry.eventID = EventTriggerType.PointerExit;
        exitEntry.callback.AddListener((data) => { OnHoverExit(); });
        eventTrigger.triggers.Add(exitEntry);

        Debug.Log("✅ EventTrigger đã setup!");
    }

    void OnHoverEnter()
    {
        Debug.Log("🟢 HOVER VÀO!");

        if (buttonImage != null && hoverSprite != null)
        {
            buttonImage.sprite = hoverSprite;
            Debug.Log("✅ Đổi thành: " + hoverSprite.name);
        }
    }

    void OnHoverExit()
    {
        Debug.Log("🔴 HOVER RA!");

        if (buttonImage != null && normalSprite != null)
        {
            buttonImage.sprite = normalSprite;
            Debug.Log("✅ Đổi lại thành: " + normalSprite.name);
        }
    }
}