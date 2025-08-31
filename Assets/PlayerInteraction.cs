using Assets;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public IHoldable _objectHoldable = null;
    public bool _isHoldItem = false;
    private Animator _animator;
    public IInteractable _objectInteractable;

    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    public void OnObjectTouched(GameObject gameObject, bool isTouching)
    {

        if (gameObject.TryGetComponent<IHoldable>(out var holdable))
        {
            if (isTouching)
                _objectHoldable = holdable;
            else
                _objectHoldable = null;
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
        var interract = Input.GetKeyUp(KeyCode.LeftControl);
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
        else if (interract && _objectInteractable != null) {
           _objectInteractable.InteractWithUnderItem(this);
        }

        Animate();
    }

    void Animate()
    {
        if (_isHoldItem)
        {
            _animator.Play("surprised");
        }
    }
}
