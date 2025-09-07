using Assets;
using Assets.ScriptableObjects;
using System.Linq;
using UnityEngine;

public class CutBox : MonoBehaviour, IInteractable
{
    private IHoldable _itemUnderBox;

    [SerializeField] Transform _itemPosition;
    
    public RecipeBook _recipeBook;
    public Transform GetTransform() => transform;
    public Transform GetItemPosition() => _itemPosition;
    public bool CanInterract(PlayerInteraction player) => player.GetInteractable() != null;

    public void Interract(PlayerInteraction player)
    {
        if (player.GetHoldable() != null)
        {
            PutUnder(player);
        }
    }

    private void PutUnder(PlayerInteraction player)
    {
        if (_itemUnderBox == null)
        {
            var objectHoldable = player.GetHoldable();
            objectHoldable.OnDrop(player);
            objectHoldable.OnTheBox(this);
            _itemUnderBox = objectHoldable;
        }
        else
        {
            var objectHoldable = _itemUnderBox;
            _itemUnderBox = null;
            objectHoldable.OnHold(player);
        }
    }


    public void InteractWithUnderItem(PlayerInteraction player)
    {
        if (_itemUnderBox != null)
        {
            var itemRef = _itemUnderBox.GetDef();
            var itemState = _itemUnderBox.GetState();
            Recipe recipe = _recipeBook.recipes.SingleOrDefault(r => r.inputs.Count() == 1 && r.inputs[0].quantity == 1
                                                                && r.inputs[0].ingredientDef == itemRef
                                                                && r.inputs[0].state == itemState);
            if (recipe)
            {
                _itemUnderBox.SetState(recipe.outputState);
            }
        }
    }
}
