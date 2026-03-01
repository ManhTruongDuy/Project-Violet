using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class ScrollingBackground : MonoBehaviour
{
    [Header("Settings")]
    public float scrollSpeedX = 0.5f;
    public float scrollSpeedY = 0f;

    private RawImage _rawImage;
    private Rect _uvRect;

    private void Awake()
    {
        _rawImage = GetComponent<RawImage>();
        _uvRect = _rawImage.uvRect;
    }

    private void Update()
    {
        // Calculate new position
        _uvRect.x += scrollSpeedX * Time.deltaTime;
        _uvRect.y += scrollSpeedY * Time.deltaTime;

        // Apply changes
        _rawImage.uvRect = _uvRect;
    }
}
