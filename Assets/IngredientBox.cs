using Assets;
using UnityEngine;

public class IngredientBox : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject _item;
    private IHoldable _itemUnderBox;

    public bool CanInterract(PlayerInteraction player)
    {
        return player._objectInteractable != null;
    }

    public Transform GetTransform()
    {
        return transform;
    }

    public void InteractWithUnderItem(PlayerInteraction player)
    {
        throw new System.NotImplementedException();
    }

    public void Interract(PlayerInteraction player)
    {
        if (player._objectHoldable == null)
        {
            var item = Instantiate<GameObject>(_item);
            item.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
            player._isHoldItem = true;
            var objectHoldable = item.GetComponent<IHoldable>();
            player._objectHoldable = objectHoldable;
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
            var objectHoldable = player._objectHoldable;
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
}
