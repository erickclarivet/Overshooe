using Assets;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] Transform _itemPosition;
    IHoldable _objectHoldable = null;
    bool _isHoldItem = false;
    Animator _animator;
    IInteractable _objectInteractable;
    private bool _interract;

    public IInteractable GetInteractable() => _objectInteractable;
    public Transform GetItemPosition() => _itemPosition;
    public Transform GetTransform() => transform;
    public IHoldable GetHoldable() => _objectHoldable;
    public void SetHoldable(IHoldable holdable) => _objectHoldable = holdable;
    public void HoldItem(bool isHoldItem) => _isHoldItem = isHoldItem;

    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    public void OnObjectTouched(GameObject gameObject, bool isTouching)
    {

        if (gameObject.TryGetComponent<IHoldable>(out var holdable))
        {
            if (isTouching)
            {
                if (_objectHoldable == null)
                    _objectHoldable = holdable;
            }
            else if (ReferenceEquals(_objectHoldable, holdable))
            {
                _objectHoldable = null;
            }
        }
        else if (gameObject.TryGetComponent<IInteractable>(out var interactable))
        {
            if (isTouching)
                _objectInteractable = interactable;
            else
                _objectInteractable = null;
        }
    }

    // Update is called once per frame
    void Update()
    {
        var grab = Input.GetKeyDown(KeyCode.Space);
        _interract = Input.GetKey(KeyCode.LeftControl);
        if (grab)
        {
            if (_objectHoldable != null)
                if (!_isHoldItem)
                    _objectHoldable.OnHold(this);
                else
                    _objectHoldable.OnDrop(this);
            if (_objectInteractable != null && _objectInteractable.CanInterract(this))
                _objectInteractable.Interract(this);
        }
        else if (_interract && _objectInteractable != null) {
           _objectInteractable.InteractWithUnderItem(this);
        }

        Animate();
    }

    public bool IsInterract() => _interract;

    void Animate()
    {
        if (_isHoldItem)
        {
            _animator.Play("surprised");
        }
    }
}
