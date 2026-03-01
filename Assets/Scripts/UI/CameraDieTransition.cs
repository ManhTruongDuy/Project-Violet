using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class CameraDieTransition : MonoBehaviour
{
    public enum TransitionType
    {
        MoveX,
        MoveY,
        Fade
    }

    [System.Serializable]
    public class TransitionItem
    {
        public string name; // Just for labeling in Inspector
        public GameObject targetObject;
        public TransitionType type;
        
        [Header("Values")]
        public float startValue;
        public float endValue;
        
        [Header("Timing")]
        public float duration = 1.0f;
        public float delay = 0.0f;
        public AnimationCurve curve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    }

    [Header("Transition List")]
    public List<TransitionItem> transitions = new List<TransitionItem>();

    [Header("References")]
    public CharacterStats playerStats; // Drag Player here
    public AudioClip deathMusic; // Music to play on death

    private bool _hasTriggered = false;

    private void Start()
    {
        // 1. Auto hide all assigned objects
        HashSet<GameObject> uniqueObjects = new HashSet<GameObject>();
        
        foreach (var item in transitions)
        {
            if (item.targetObject != null)
            {
                uniqueObjects.Add(item.targetObject);
            }
        }

        foreach (var obj in uniqueObjects)
        {
            obj.SetActive(false);
        }

        // Auto-find player stats if not assigned
        if (playerStats == null)
        {
             GameObject player = GameObject.FindGameObjectWithTag("Player");
             if (player != null) playerStats = player.GetComponent<CharacterStats>();
        }
    }

    private void Update()
    {
        if (!_hasTriggered && playerStats != null)
        {
            if (playerStats.IsDead || playerStats.currentHealth <= 0)
            {
                _hasTriggered = true;
                FreezeAllEntities();
                PlayDieSequence();
            }
        }
    }

    private void FreezeAllEntities()
    {
        // 1. Freeze Enemies
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (var e in enemies)
        {
            if (e != null)
            {
                e.enabled = false; // Disable script update
                if (e.GetComponent<Animator>() != null) e.GetComponent<Animator>().speed = 0; // Freeze animation
                if (e.GetComponent<Rigidbody2D>() != null) e.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            }
        }

        // 2. Freeze Player (Double check, though DeathState usually handles it)
        if (playerStats != null)
        {
            // Optional: Ensure player script is disabled if you want TOTAL freeze
            // MonoBehaviour playerScript = playerStats.GetComponent<Player>();
            // if (playerScript != null) playerScript.enabled = false; 
            
            // But usually we want PlayerDeathState to run to show death anim.
            // So we just ensure physics are static (DeathState does this).
        }
    }

    [ContextMenu("Test Play Die")]
    public void PlayDieSequence()
    {
        StopAllCoroutines();

        // Play Death Music
        if (AudioManager.Instance != null && deathMusic != null)
        {
            AudioManager.Instance.PlayMusic(deathMusic);
        }

        // 2. Play Transitions
        foreach (var item in transitions)
        {
            if (item.targetObject != null)
            {
                // Don't activate immediately if there is a delay, let the coroutine handle it.
                // But if delay is 0, we can active. 
                // However, consistent logic is best: Coroutine handles activation.
                StartCoroutine(ProcessTransition(item));
            }
        }
    }

    private IEnumerator ProcessTransition(TransitionItem item)
    {
        // Initial Delay
        if (item.delay > 0) yield return new WaitForSeconds(item.delay);

        // Activate Object Now
        item.targetObject.SetActive(true);

        float elapsed = 0f;
        RectTransform rect = item.targetObject.GetComponent<RectTransform>();
        CanvasGroup group = item.targetObject.GetComponent<CanvasGroup>();

        // Setup Initial State immediately upon activation
        switch (item.type)
        {
            case TransitionType.MoveX:
                if (rect != null) 
                    rect.anchoredPosition = new Vector2(item.startValue, rect.anchoredPosition.y);
                break;
            case TransitionType.MoveY:
                if (rect != null) 
                    rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, item.startValue);
                break;
            case TransitionType.Fade:
                // Auto-add CanvasGroup if missing for Fade
                if (group == null) group = item.targetObject.AddComponent<CanvasGroup>();
                group.alpha = item.startValue;
                break;
        }

        // Lerp Loop
        while (elapsed < item.duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / item.duration);
            float value = Mathf.LerpUnclamped(item.startValue, item.endValue, item.curve.Evaluate(t));

            switch (item.type)
            {
                case TransitionType.MoveX:
                    if (rect != null) 
                        rect.anchoredPosition = new Vector2(value, rect.anchoredPosition.y);
                    break;
                case TransitionType.MoveY:
                    if (rect != null) 
                        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, value);
                    break;
                case TransitionType.Fade:
                    if (group != null) group.alpha = value;
                    break;
            }

            yield return null;
        }

        // Finalize value
        switch (item.type)
        {
            case TransitionType.MoveX:
                if (rect != null) 
                    rect.anchoredPosition = new Vector2(item.endValue, rect.anchoredPosition.y);
                break;
            case TransitionType.MoveY:
                if (rect != null) 
                    rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, item.endValue);
                break;
            case TransitionType.Fade:
                if (group != null) group.alpha = item.endValue;
                break;
        }
    }
}
