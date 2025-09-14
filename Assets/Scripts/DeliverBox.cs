using Assets;
using Assets.ScriptableObjects;
using Assets.Scripts;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DeliverBox : MonoBehaviour, IInteractable
{
    private IHoldable _itemUnderBox;

    [SerializeField] Transform _itemPosition;
    public Transform GetTransform() => transform;
    public Transform GetItemPosition() => _itemPosition;
    public bool CanInterract(PlayerInteraction player) => player.GetInteractable() != null;
    //public List<Recipe> _commandRecipes;

    [SerializeField] RecipesPanel _recipesPanel; 

    public void Interract(PlayerInteraction player)
    {
        if (player.GetHoldable() != null)
        {
            PutUnder(player);
        }
    }

    private void PutUnder(PlayerInteraction player)
    {
        var playerItem = player.GetHoldable();
        if (playerItem == null) return;

        var playerItemRef = playerItem.GetDef();
        var playerItemState = playerItem.GetState();

        var recipe = _recipesPanel.IsDeliverable(playerItemRef, playerItemState);
        if (recipe != null)
        {
            var objectHoldable = playerItem;
            objectHoldable.OnDrop(player);
            player.HoldItem(false);
            player.SetHoldable(null);
            objectHoldable.Destroy();
            _recipesPanel.RemoveRecipe(recipe);
        }
    }

    public void InteractWithUnderItem(PlayerInteraction player)
    {
        return;
    }

}
