using Assets;
using Assets.ScriptableObjects;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class Food : MonoBehaviour, IHoldable
{
    [SerializeField] IngredientDef _ingredientDef;
    [SerializeField] IngredientState _currentState;

    public IngredientDef GetDef()
    {
        return _ingredientDef;
    }

    public IngredientState GetState()
    {
        return _currentState;
    }

    public void SetDef(IngredientDef ingredientDef)
    {
    }

    public void SetState(IngredientState ingredientState)
    {
        _currentState = ingredientState;
        var stateVisuals = _ingredientDef.stateVisuals.SingleOrDefault(s => s.state == ingredientState);
        GetComponent<MeshFilter>().mesh = stateVisuals.mesh;
        GetComponent<MeshRenderer>().materials = stateVisuals.materials;
    }

    public void Interract(IInteractable cutBox)
    {
        //var index = _index + 1;
        //if (index < _states.Count)
        //{
        //    GetComponent<MeshFilter>().mesh = _states[index];
        //    _index = index;
        //}
    }

    public void OnDrop(PlayerInteraction player)
    {
        transform.SetParent(null);
        transform.GetComponent<Rigidbody>().isKinematic = false;
        player.HoldItem(false);
    }

    public void OnHold(PlayerInteraction player)
    {
        var itemTransform = player.GetItemPosition();
        transform.SetParent(player.GetTransform());
        transform.GetComponent<Rigidbody>().isKinematic = true;
        transform.localRotation = Quaternion.Euler(0,0,0);
        transform.localPosition = new Vector3(itemTransform.localPosition.x, itemTransform.localPosition.y, itemTransform.localPosition.z);
        player.HoldItem(true);
    }

    public void OnTheBox(IInteractable interactable)
    {
        var parentTransform = interactable.GetTransform();
        var itemTransform = interactable.GetItemPosition();
        transform.SetParent(parentTransform);
        transform.GetComponent<Rigidbody>().isKinematic = true;
        transform.localRotation = Quaternion.Euler(0, 0, 0);
        transform.localPosition = new Vector3(itemTransform.localPosition.x, itemTransform.localPosition.y, itemTransform.localPosition.z);
    }

    public void SetItem(IngredientDef def, IngredientState state)
    {
        _ingredientDef = def;
        SetState(state);
    }

    public void Destroy()
    {
        Destroy(this.gameObject);
    }
}
