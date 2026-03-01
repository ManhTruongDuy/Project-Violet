using UnityEngine;
using System.Collections;

public class ObjectPopEffect : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Thời gian hiệu ứng")]
    public float duration = 0.5f;

    [Tooltip("Đường cong hiệu ứng (Nên chỉnh vượt quá 1 để tạo độ nảy)")]
    public AnimationCurve popCurve = new AnimationCurve(
        new Keyframe(0f, 0f), 
        new Keyframe(0.7f, 1.2f), // Nảy lên quá 1 một chút
        new Keyframe(1f, 1f)      // Về lại 1
    );

    [Header("Pivot (Optional)")]
    [Tooltip("Nếu Pivot của Sprite chưa ở dưới đáy, bật cái này để script tự chỉnh Pivot giả (chỉ dùng cho Transform thường, không dùng cho UI RectTransform phức tạp)")]
    public bool forcePivotBottom = false;

    private Vector3 originalScale;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void OnEnable()
    {
        // Reset scale về 0 trước khi play
        transform.localScale = Vector3.zero;
        StopAllCoroutines();
        StartCoroutine(PlayPopEffect());
    }

    private IEnumerator PlayPopEffect()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t =  Mathf.Clamp01(elapsed / duration);
            
            // Lấy giá trị từ Curve
            float scaleValue = popCurve.Evaluate(t);

            // Áp dụng Scale. 
            // Nếu muốn "mở từ dưới lên", thì Pivot của object phải nằm ở dưới (Bottom).
            transform.localScale = originalScale * scaleValue;

            yield return null;
        }

        // Đảm bảo kết thúc đúng scale gốc
        transform.localScale = originalScale;
    }
}
