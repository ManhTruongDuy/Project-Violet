using UnityEngine;

public class AntiFlip : MonoBehaviour
{
    private Vector3 initialScale;

    private void Awake()
    {
        initialScale = transform.localScale;
    }

    private void LateUpdate()
    {
        if (transform.parent != null)
        {
            // Use Global Scale (lossyScale) of parent to handle deep hierarchies correctly.
            float parentGlobalX = transform.parent.lossyScale.x;
            
            Vector3 s = transform.localScale;
            
            // We want our Global Scale X to be Positive.
            // Global = ParentGlobal * Local.
            // Local Sign must match ParentGlobal Sign to produce Positive Global (since Neg*Neg=Pos, Pos*Pos=Pos).
            
            s.x = Mathf.Abs(s.x) * Mathf.Sign(parentGlobalX);
            
            transform.localScale = s;
        }
    }
}
