using UnityEngine;
using System.Collections.Generic;

public class MuzzleFlash : MonoBehaviour
{
    [Header("General Settings")]
    public float lifetime = 0.5f;
    public bool destroyOnAnimEnd = true; 
    public float animSpeed = 1f;

    [Header("Smoke Effect Settings (FX 1)")]
    public bool isSmokeEffect;
    public Color[] smokeColors = new Color[3] { Color.grey, Color.white, Color.black };
    public float spreadSpeed = 2f;
    public float smokeLifetime = 0.3f; 
    
    
    private List<Transform> smokeParts = new List<Transform>();
    
    
    private Vector3[] spreadDirections = new Vector3[] 
    { 
        new Vector3(0.5f, 0.5f, 0).normalized, 
        new Vector3(1f, 0f, 0).normalized, 
        new Vector3(0.5f, -0.5f, 0).normalized 
    };

    private void Start()
    {
        
        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.speed = animSpeed;
            if (destroyOnAnimEnd)
            {
                
                float clipLength = anim.GetCurrentAnimatorStateInfo(0).length;
                
                if (animSpeed != 0) lifetime = clipLength / animSpeed;
            }
        }

        Destroy(gameObject, lifetime);

        
        if (isSmokeEffect)
        {
            SpawnSmoke();
        }
    }

    private void SpawnSmoke()
    {
        SpriteRenderer mainSR = GetComponent<SpriteRenderer>();
        if (mainSR == null) return;

        for (int i = 0; i < 3; i++)
        {
            
            
            
            
            
            
            GameObject smoke = new GameObject($"Smoke_{i}");
            smoke.transform.position = transform.position;
            smoke.transform.rotation = transform.rotation;
            smoke.transform.localScale = transform.localScale;
            smoke.transform.SetParent(transform); 

            SpriteRenderer sr = smoke.AddComponent<SpriteRenderer>();
            sr.sprite = mainSR.sprite;
            
            if (i < smokeColors.Length) sr.color = smokeColors[i];
            
            sr.sortingOrder = mainSR.sortingOrder - 1; 

            smokeParts.Add(smoke.transform);
        }
    }

    private void Update()
    {
        if (isSmokeEffect)
        {
            for (int i = 0; i < smokeParts.Count; i++)
            {
                if (smokeParts[i] != null && i < spreadDirections.Length)
                {
                    
                    
                    
                    smokeParts[i].Translate(spreadDirections[i] * spreadSpeed * Time.deltaTime);
                }
            }
        }
    }
}
