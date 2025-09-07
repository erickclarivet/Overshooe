using Assets.ScriptableObjects;
using UnityEditor;
using UnityEngine;

namespace Assets
{
    public interface IInteractable
    {
        bool CanInterract(PlayerInteraction player);
        void Interract(PlayerInteraction player);
        Transform GetTransform();
        Transform GetItemPosition();

        void InteractWithUnderItem(PlayerInteraction player);
    }
 
    public interface IHoldable
    {
        void OnHold(PlayerInteraction player);
        void OnDrop(PlayerInteraction player);
        
        void OnTheBox(IInteractable interractable);
        void Interract(IInteractable interractable);
        IngredientDef GetDef();
        IngredientState GetState();
        void SetDef(IngredientDef ingredientDef);
        void SetState(IngredientState ingredientState);

        void SetItem(IngredientDef def, IngredientState state);

        void Destroy();
    }
}