using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 10f;
    public float damage = 5f;
    public float lifetime = 2f;
    public Vector2 direction;
    public Vector2 knockback = new Vector2(2f, 1f);

    [Header("Visuals")]
    public GameObject hitEffect; 
    public bool isAfterImageEffect = false;
    public float afterImageRate = 0.05f;
    public Color afterImageColor = new Color(0.5f, 0.5f, 1f, 0.5f);
    public LayerMask groundLayer;

    private float afterImageTimer;
    private SpriteRenderer sr;
    private System.Collections.Generic.List<GameObject> activeGhosts = new System.Collections.Generic.List<GameObject>();
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        
        if (isAfterImageEffect) afterImageRate = 0.02f; 
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (isAfterImageEffect)
        {
            HandleAfterImage();
        }
    }
    
    private void OnDestroy()
    {
        foreach (var ghost in activeGhosts)
        {
            if (ghost != null) Destroy(ghost);
        }
        activeGhosts.Clear();
    }

    private void HandleAfterImage()
    {
        afterImageTimer -= Time.deltaTime;
        if (afterImageTimer <= 0)
        {
            CreateAfterImage();
            afterImageTimer = afterImageRate;
        }
    }

    private void CreateAfterImage()
    {
        if (sr == null) return;

        GameObject ghost = new GameObject("ProjAfterImage");
        ghost.transform.position = transform.position;
        ghost.transform.localScale = transform.localScale;
        ghost.transform.rotation = transform.rotation;

        GhostEffect ghostScript = ghost.AddComponent<GhostEffect>();
        ghostScript.Init(sr.sprite, afterImageColor, 0.5f, sr.sortingOrder - 1);
        
        // No need to track in activeGhosts list if GhostEffect handles self-destruct 
        // But if we want to clean up instantly on OnDestroy, we can keep track.
        // However, the issue was dependency on Projectile. Let's let ghosts live their own life.
    }

    // Removed FadeAfterImage coroutine as it is now in GhostEffect

    public string ignoreTag;

    public void Initialize(Vector2 dir, string _ignoreTag = "")
    {
        direction = dir.normalized;
        ignoreTag = _ignoreTag;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        
        if (rb != null)
        {
            rb.linearVelocity = direction * speed;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Ignore trigger colliders?
        if (collision.isTrigger) return;
        
        if (((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
             SpawnHitEffect();
             Destroy(gameObject); 
             return;
        }

        // Ignore self/owner
        if (!string.IsNullOrEmpty(ignoreTag) && collision.CompareTag(ignoreTag)) return;

        IDamageable target = collision.GetComponent<IDamageable>();
        if (target != null) 
        {
             
             
             
             
             
            Vector2 kbDir = direction * knockback.x;
            kbDir.y = knockback.y;

            target.Damage(damage, kbDir);
            SpawnHitEffect();
            Destroy(gameObject);
        }
    }
    
    private void SpawnHitEffect()
    {
        if (hitEffect != null)
        {
            Instantiate(hitEffect, transform.position, Quaternion.identity);
        }
    }
}
