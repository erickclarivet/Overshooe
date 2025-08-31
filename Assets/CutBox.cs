using Assets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CutBox : MonoBehaviour, IInteractable
{
    private IHoldable _itemUnderBox;

    public bool CanInterract(PlayerInteraction player)
    {
        return player._objectInteractable != null;
    }

    public Transform GetTransform()
    {
        return transform;
    }

    public void Interract(PlayerInteraction player)
    {
        if (player._objectHoldable != null)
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


    public void InteractWithUnderItem(PlayerInteraction player)
    {
        if (_itemUnderBox != null)
        {
            _itemUnderBox.Interract(this);
        }
    }
}
