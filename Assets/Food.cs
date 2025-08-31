using Assets;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class Food : MonoBehaviour, IHoldable
{
    [SerializeField] List<Mesh> _states;
    [SerializeField] Material _material;
    int _index = 0;

    public void Start()
    {
        gameObject.AddComponent<MeshRenderer>().materials.Append(_material);
        gameObject.AddComponent<MeshFilter>().mesh = _states[_index];
    }

    public void Interract(IInteractable cutBox)
    {
        var index = _index + 1;
        if (index < _states.Count)
        {
            GetComponent<MeshFilter>().mesh = _states[index];
            _index = index;
        }
    }

    public void OnDrop(PlayerInteraction player)
    {
        transform.SetParent(null);
        transform.GetComponent<Rigidbody>().isKinematic = false;
        player._isHoldItem = false;
    }

    public void OnHold(PlayerInteraction player)
    {
        transform.SetParent(player.transform);
        transform.GetComponent<Rigidbody>().isKinematic = true;
        transform.localPosition = new Vector3(transform.localPosition.x, 0.7f, transform.localPosition.z);
        player._isHoldItem = true;
    }

    public void OnTheBox(IInteractable interactable)
    {
        var parentTransform = interactable.GetTransform();
        transform.SetParent(parentTransform);
        transform.GetComponent<Rigidbody>().isKinematic = true;
        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z);
    }
}
