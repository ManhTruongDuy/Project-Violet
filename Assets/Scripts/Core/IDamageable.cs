using UnityEngine;

public interface IDamageable
{
    void Damage(float amount, Vector2 knockbackDir);
    void Heal(float amount);
}
