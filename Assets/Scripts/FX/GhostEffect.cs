using UnityEngine;
using System.Collections;

public class GhostEffect : MonoBehaviour
{
    public float duration = 0.5f;
    public float startAlpha = 0.5f;
    private SpriteRenderer sr;

    public void Init(Sprite sprite, Color color, float _duration, int sortingOrder)
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();

        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = sortingOrder;
        duration = _duration;
        startAlpha = color.a;

        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, 0f, elapsed / duration);
            if (sr != null)
            {
                Color c = sr.color;
                c.a = newAlpha;
                sr.color = c;
            }
            yield return null;
        }
        Destroy(gameObject);
    }
}
