using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class CameraOpenTransition : MonoBehaviour
{
    [System.Serializable]
    public class TransitionItem
    {
        public GameObject targetObject;
        public bool fadeIn; // true = fade in, false = fade out (if needed) or just show
        public float duration = 0.5f;
        public float delay = 0.0f;
    }

    [Header("Step 1: On Open")]
    public List<GameObject> objectsToHide;   // e.g. HealthBar
    public List<TransitionItem> objectsToShow; // e.g. Notification (Fade In)

    [Header("Step 2: Revert")]
    public float revertDelay = 3.0f; // Time to wait before reverting
    
    private void Start()
    {
        // Auto-hide the "Show" objects initially so they aren't visible at start
        foreach (var item in objectsToShow)
        {
            if (item.targetObject != null)
            {
                item.targetObject.SetActive(false);
            }
        }
    }

    public void PlayOpenSequence()
    {
        StartCoroutine(SequenceRoutine());
    }

    private IEnumerator SequenceRoutine()
    {
        // 1. Hide Objects immediately (or fade out if we wanted to be fancy, but "ẩn" usually means disappear)
        foreach (var obj in objectsToHide)
        {
            if (obj != null) obj.SetActive(false);
        }

        // 2. Show Objects (Transition)
        foreach (var item in objectsToShow)
        {
            if (item.targetObject != null)
            {
                StartCoroutine(ProcessShow(item));
            }
        }

        // 3. Wait
        yield return new WaitForSeconds(revertDelay);

        // 4. Revert
        // Show Hidden Objects
        foreach (var obj in objectsToHide)
        {
            if (obj != null) obj.SetActive(true);
        }

        // Hide Shown Objects (Fade Out)
        foreach (var item in objectsToShow)
        {
            if (item.targetObject != null)
            {
                StartCoroutine(ProcessHide(item));
            }
        }
    }

    private IEnumerator ProcessShow(TransitionItem item)
    {
        if (item.delay > 0) yield return new WaitForSeconds(item.delay);

        item.targetObject.SetActive(true);
        CanvasGroup group = item.targetObject.GetComponent<CanvasGroup>();
        
        // If Fade In requested and CanvasGroup exists
        if (item.fadeIn && group != null)
        {
            group.alpha = 0f;
            float elapsed = 0f;
            while (elapsed < item.duration)
            {
                elapsed += Time.deltaTime;
                group.alpha = Mathf.Clamp01(elapsed / item.duration);
                yield return null;
            }
            group.alpha = 1f;
        }
    }

    private IEnumerator ProcessHide(TransitionItem item)
    {
        CanvasGroup group = item.targetObject.GetComponent<CanvasGroup>();

        // Fade Out if possible
        if (item.fadeIn && group != null) // Reusing "fadeIn" flag to imply it supports fading
        {
            float elapsed = 0f;
            float startAlpha = group.alpha;
            while (elapsed < item.duration)
            {
                elapsed += Time.deltaTime;
                group.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / item.duration);
                yield return null;
            }
            group.alpha = 0f;
        }

        item.targetObject.SetActive(false);
    }
}
