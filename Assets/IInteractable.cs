using UnityEditor;
using UnityEngine;

namespace Assets
{
    public interface IInteractable
    {
        bool CanInterract(PlayerInteraction player);
        void Interract(PlayerInteraction player);
        Transform GetTransform();

        void InteractWithUnderItem(PlayerInteraction player);
    }
 
    public interface IHoldable
    {
        void OnHold(PlayerInteraction player);
        void OnDrop(PlayerInteraction player);
        
        void OnTheBox(IInteractable interractable);
        void Interract(IInteractable interractable);
    }
}