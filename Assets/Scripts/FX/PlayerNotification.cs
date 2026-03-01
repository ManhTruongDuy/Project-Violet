using UnityEngine;
using System.Collections;

public class PlayerNotification : MonoBehaviour
{
    [Header("Child Objects")]
    public GameObject interactIcon;   
    public GameObject incompleteIcon;
    public GameObject completeIcon;  

    [Header("Settings")]
    public float shakeDuration = 0.5f;
    public float shakeStrength = 0.2f;

    private void Start()
    {
        HideAll();
    }

    private void HideAll()
    {
        if (interactIcon != null) interactIcon.SetActive(false);
        if (incompleteIcon != null) incompleteIcon.SetActive(false);
        if (completeIcon != null) completeIcon.SetActive(false);
    }
    public void ShowInteract(bool show)
    {
        if (show)
        {
            if (interactIcon != null && !interactIcon.activeSelf)
            {
                interactIcon.SetActive(true);
                if (incompleteIcon != null) incompleteIcon.SetActive(false);
                if (completeIcon != null) completeIcon.SetActive(false);
                
                Debug.Log("Showed Interact Icon");
            }
        }
        else
        {
            if (interactIcon != null && interactIcon.activeSelf)
            {
                interactIcon.SetActive(false);
                Debug.Log("Hidden Interact Icon");
            }
        }
    }

    public void PlayIncompleteAnim()
    {
        if (interactIcon != null) interactIcon.SetActive(false);
        if (completeIcon != null) completeIcon.SetActive(false);

        if (incompleteIcon != null)
        {
            incompleteIcon.SetActive(true);
            StartCoroutine(ShakeRoutine(incompleteIcon));
        }
    }

    public void PlayCompleteAnim()
    {
        if (interactIcon != null) interactIcon.SetActive(false);
        if (incompleteIcon != null) incompleteIcon.SetActive(false);

        if (completeIcon != null)
        {
            completeIcon.SetActive(true);
        }
    }

    private IEnumerator ShakeRoutine(GameObject icon)
    {
        Vector3 initialPos = icon.transform.localPosition;

        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-shakeStrength, shakeStrength) + initialPos.x;
            float y = Random.Range(-shakeStrength/2f, shakeStrength/2f) + initialPos.y;
            icon.transform.localPosition = new Vector3(x, y, initialPos.z);
            
            elapsed += Time.deltaTime;
            yield return null;
        }

        icon.transform.localPosition = initialPos;
        yield return new WaitForSeconds(0.5f);
        icon.SetActive(false);
        if (interactIcon != null) interactIcon.SetActive(true);
    }
}
