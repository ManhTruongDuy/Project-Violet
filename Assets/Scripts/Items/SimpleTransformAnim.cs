using UnityEngine;

public class SimpleTransformAnim : MonoBehaviour
{
    [Header("Quay Flip (Xoay quanh cột đứng)")]
    public float rotationSpeed = 150.0f;

    [Header("Nhún Nhảy Lên Xuống (Trục Y)")]
    public float bounceAmplitude = 0.5f;
    public float bounceFrequency = 2.0f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        float newY = startPosition.y + Mathf.Sin(Time.time * bounceFrequency) * bounceAmplitude;
        transform.localPosition = new Vector3(startPosition.x, newY, startPosition.z);
    }
}