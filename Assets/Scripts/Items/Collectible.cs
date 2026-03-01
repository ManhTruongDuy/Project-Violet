using UnityEngine;

public enum CollectibleType { Coin, Crystal }

public class Collectible : MonoBehaviour
{
    [Header("Settings")]
    public CollectibleType type;
    public int minScore = 50;
    public int maxScore = 100;
    
    [Header("Movement")]
    public float bounceForce = 5f;
    public float scatterRadius = 1f;
    public float magnetRange = 3f;
    public float flySpeed = 10f;
    
    [Header("Components")]
    public Rigidbody2D rb;
    public Collider2D col;

    private Transform playerTransform;
    private bool isMagnetized = false;
    private bool canBeCollected = false;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (col == null) col = GetComponent<Collider2D>();
    }

    private void Start()
    {
        // Setup Score Range based on type
        if (type == CollectibleType.Crystal)
        {
            minScore = 100;
            maxScore = 200;
        }
        
        canBeCollected = true;
    }

    private void Update()
    {
        // Simple Magnet Logic via OverlapCircle for detection
        if (playerTransform == null)
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, magnetRange, LayerMask.GetMask("Player"));
            if (hit != null)
            {
                playerTransform = hit.transform;
                if (rb != null) rb.gravityScale = 0; // Disable gravity when flying
            }
        }
        else
        {
            // Fly to Player
            transform.position = Vector3.MoveTowards(transform.position, playerTransform.position, flySpeed * Time.deltaTime * 2f);

            if (Vector3.Distance(transform.position, playerTransform.position) < 0.5f)
            {
                Collect();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (canBeCollected && collision.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
         // Calculate Score
        int score = Random.Range(minScore, maxScore + 1);
        
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(score);
            if (type == CollectibleType.Coin) ScoreManager.Instance.AddCoin(1);
            else if (type == CollectibleType.Crystal) ScoreManager.Instance.AddCrystal(1);
        }

        Debug.Log($"Collected {type}: {score} points!");
        Destroy(gameObject);
    }
}
