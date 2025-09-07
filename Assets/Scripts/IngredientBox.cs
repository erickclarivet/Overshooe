using Assets;
using Assets.ScriptableObjects;
using Assets.Scripts;
using System.Linq;
using UnityEngine;

public class IngredientBox : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform _itemPosition;
    [SerializeField] private GameObject _item;
    IHoldable _itemUnderBox;
    StationType _stationType = StationType.Assemble;
    public RecipeBook _recipeBook;

    public Transform GetTransform() => transform;
    public Transform GetItemPosition() => _itemPosition;
    public bool CanInterract(PlayerInteraction player) => player.GetInteractable() != null;

    public void Interract(PlayerInteraction player)
    {
        if (player.GetHoldable() == null)
        {
            var item = Instantiate<GameObject>(_item);
            item.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
            player.HoldItem(true);
            var objectHoldable = item.GetComponent<IHoldable>();
            player.SetHoldable(objectHoldable);
            objectHoldable.OnHold(player);
        }
        else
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
            player.SetHoldable(null);
            player.HoldItem(false);
        }
        else
        {
            var objectHoldable = _itemUnderBox;
            objectHoldable.OnHold(player);
            _itemUnderBox = null;
        }
    }

    public void InteractWithUnderItem(PlayerInteraction player)
    {
        var playerItem = player.GetHoldable();
        if (_itemUnderBox == null || playerItem == null) return;

        // No action if same object
        if (ReferenceEquals(_itemUnderBox, playerItem)) return;

        var playerItemRef = playerItem.GetDef();
        var playerItemState = playerItem.GetState();
        var itemRef = _itemUnderBox.GetDef();
        var itemState = _itemUnderBox.GetState();
        var recipe = RecipeHelper.FindTwoInputRecipe(_recipeBook, _stationType,
        playerItemRef, playerItemState, itemRef, itemState);
        if (recipe != null) {
            _itemUnderBox.SetItem(recipe.outputIngredient, recipe.outputState);
            var objectHoldable = playerItem;
            objectHoldable.OnDrop(player);
            player.HoldItem(false);
            player.SetHoldable(null);
            objectHoldable.Destroy();
       }
    }
}
