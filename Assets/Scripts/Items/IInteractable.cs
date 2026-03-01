using UnityEngine;

public interface IInteractable
{
    void Interact(Player player);
    void OnEnterRange(Player player);
    void OnExitRange(Player player);
}
