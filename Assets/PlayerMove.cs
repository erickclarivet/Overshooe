using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

// TODO :
/* - Find overcooked camera angle (prob orthographic ?)
 * - move character pivot droite gauche v
 * - hold/drop holdable object v
 * - interact with object to create holdable object v
 * - all interact object can hold a holdable object => almost => to do better
 * - interact with object that contains other object to make it evoluate => can evoluate object
 *  - put a timer + progress bar to transform to last element
 * - hold object that allows to interact with other 
 */
public class PlayerMove : MonoBehaviour
{
    [SerializeField] float _moveSpeed;
    float _moveX;
    float _moveZ;
    Animator _animator;
    CharacterController _characterController;

    // Start is called before the first frame update
    void Start()
    {
        _characterController = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        _moveX = Input.GetAxis("Horizontal");
        _moveZ = Input.GetAxis("Vertical");
        if (!IsGrounded())
        {
            _characterController.Move(new Vector3(0, -0.07f, 0));
        }
        if (transform.position.y < 0)
        {
            transform.position = new Vector3(transform.position.x, 0, transform.position.z);
        }
        _characterController.Move(new Vector3(_moveX * _moveSpeed, 0, _moveZ * _moveSpeed));
        if (_moveZ > 0)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(transform.rotation.x, 0, transform.rotation.z), 0.2f);
        }
        else if (_moveZ < 0)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(transform.rotation.x, 180, transform.rotation.z), 0.2f);
        }
        if (_moveX > 0)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(transform.rotation.x, 90, transform.rotation.z), 0.2f);
        }
        else if (_moveX < 0) {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(transform.rotation.x, 270, transform.rotation.z), 0.2f);
        }
        Animate();
    }

    private void Animate()
    {
        if (_moveZ == 0 && _moveX == 0)
        {
            _animator.Play("idle");
        }
        else if (_moveZ != 0 || _moveZ != 0)
        {
            _animator.Play("move");
        }
    }

    private bool IsGrounded()
    {
        return _characterController.isGrounded;
    }
}
