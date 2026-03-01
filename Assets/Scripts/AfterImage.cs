using UnityEngine;

public class AfterImage : MonoBehaviour
{
    private SpriteRenderer sr;
    private SpriteRenderer playerSR;
    private Color color;
    private bool initialized = false;

    public void Init(SpriteRenderer playerSprite, float alphaDecay)
    {
        sr = GetComponent<SpriteRenderer>();
        playerSR = playerSprite;

        sr.sprite = playerSR.sprite;
        transform.position = playerSR.transform.position;
        transform.localScale = playerSR.transform.lossyScale;
        transform.rotation = playerSR.transform.rotation;

        color = playerSR.color;
        color.a = 0.5f;
        sr.color = color;

        Destroy(gameObject, 0.5f);
        initialized = true;
    }

    private void Update()
    {
        if (!initialized) return;

        color.a -= Time.deltaTime * 3f;
        sr.color = color;
        if (color.a <= 0) Destroy(gameObject);
    }
}