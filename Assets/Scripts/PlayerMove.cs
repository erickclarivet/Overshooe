using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

// TODO :
/* - Find overcooked camera angle (prob orthographic ?) v
 *  => DO BETTER
 * - move character pivot droite gauche v
 * - hold/drop holdable object v
 * - interact with object to create holdable object v
 * - all interact object can hold a holdable object v
 *   => if objet small not touched by interacted zone => bigger ?
 * - interact with object that contains other to make it evoluate => can from recipe v 
 *   => add player animation ?
 *   => multiple ingredients => QUANTITY USELESS FOR NOW !
 * - combinate two element (one on the table + in hand) => not pretty but works v
 *   => issue when change objet with prefab size
 * - Put object in middle of box or hand when hold or put under v
 * - better collision -> user go up the boxes or food, thats not good. v
 *   => fixed with groundcheck + square collider on food
 * - put a timer + progress bar to transform for cuting or cooking v
 *   => do better
 * - box to deliver, when put elem that is in the list, it destroy and remove from list v
 * - add recipes on top of screen and doing make it disapear v
 * - hold object that allows to interact with other or contains other (knife or pan)
 * - push code in new git project name undercooked
 * BONUS: 
 * - Underline object player can interact with
 * -------------------------------------------------------
 * - REWORK OF ALL
 * - change prefab/game object name when change food
 * - use station type
 * - Rework rotation character
 * - put everything as prefabs
 * - add shadders => WHY NOT ?
 * - add better light
 * - add ground
 * - add score
 * - make it easy to add struff by design not all code
 * - found better models
 * - DO LEVELS
 * - optiomisation
 */
public class PlayerMove : MonoBehaviour
{
    [SerializeField] float _moveSpeed;
    float _moveX;
    float _moveZ;
    Animator _animator;
    CharacterController _characterController;
    [SerializeField] Transform _groundCheck;
    [SerializeField] LayerMask _groundMask;
    [SerializeField] float _groundRadius;
    [SerializeField] float _baseStepOffset = 0.3f;
    [SerializeField] float _gravity = -9.81f;
    float _velY;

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
        Vector3 input = new Vector3(_moveX, 0f, _moveZ);

        var isGrounded = IsGrounded();
       // Debug.Log($"isGrounded:{isGrounded}:input = {input}");
        _characterController.stepOffset = isGrounded ? _baseStepOffset : 0f;
        //if (input.sqrMagnitude > 1f) input.Normalize(); // force to go until 1 max not more

        if (isGrounded && _velY < 0f) _velY = -2f;  // stuck to ground
        else _velY += _gravity * Time.deltaTime; // TO MAKE IT FALL WITH GRAVITY 
        // HARD TO UNDERSTAND :
        // speed variation = _gravity * Time.deltaTime => how much speed change from time spent (since last frame) delta time
        // new speed = old speed + speed variation
        Vector3 move = input * _moveSpeed;
        move.y = _velY;

        // distance = v * time spent (since last frame) delta time
        _characterController.Move(move * Time.deltaTime); 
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
        return Physics.CheckSphere(_groundCheck.position, _groundRadius, _groundMask, QueryTriggerInteraction.Ignore);
        //return _characterController.isGrounded;
    }
}
