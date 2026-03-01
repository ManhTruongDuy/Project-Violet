using UnityEngine;
using System.Collections;

public class RotateInertia : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Góc quay mỗi lần kích hoạt (độ)")]
    public float rotateAngle = 30f;
    [Tooltip("Thời gian để quay hết góc 30 độ đó")]
    public float moveDuration = 0.2f;
    [Tooltip("Trục quay (thường là 0,0,1 cho 2D UI)")]
    public Vector3 rotationAxis = new Vector3(0, 0, 1);
    [Tooltip("Đường cong chuyển động quay")]
    public AnimationCurve moveCurve = AnimationCurve.Linear(0, 0, 1, 1);

    [Header("Shake/Inertia Settings")]
    [Tooltip("Thời gian rung sau khi dừng")]
    public float shakeDuration = 0.5f;
    [Tooltip("Độ mạnh của cú rung (độ lệch tối đa)")]
    public float shakeStrength = 5f;
    [Tooltip("Tốc độ rung (tần số)")]
    public float shakeFrequency = 20f;

    [Header("Control")]
    public bool playOnStart = false;
    public bool loop = true;
    public float delayBetweenSpins = 0.5f;

    private void Start()
    {
        if (playOnStart)
        {
            Play();
        }
    }

    [ContextMenu("Play Effect")]
    public void Play()
    {
        StopAllCoroutines();
        StartCoroutine(ProcessRotationLoop());
    }

    private IEnumerator ProcessRotationLoop()
    {
        do
        {
            // 1. Pha Quay (Rotation Phase)
            Quaternion startRot = transform.localRotation;
            Quaternion targetRot = startRot * Quaternion.Euler(rotationAxis * rotateAngle);
            
            float elapsed = 0f;
            while (elapsed < moveDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / moveDuration);
                float curveT = moveCurve.Evaluate(t);

                transform.localRotation = Quaternion.LerpUnclamped(startRot, targetRot, curveT);
                yield return null;
            }

            transform.localRotation = targetRot;

            // 2. Pha Rung (Shake/Inertia Phase)
            elapsed = 0f;
            while (elapsed < shakeDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / shakeDuration);
                float damper = 1f - t; 
                
                float offsetAmount = Mathf.Sin(elapsed * shakeFrequency) * shakeStrength * damper;
                
                // Rung quanh vị trí đích
                transform.localRotation = targetRot * Quaternion.Euler(rotationAxis * offsetAmount);

                yield return null;
            }

            // Kết thúc pha này
            transform.localRotation = targetRot;

            // 3. Nghỉ
            if (loop) yield return new WaitForSeconds(delayBetweenSpins);

        } while (loop);
    }
}
