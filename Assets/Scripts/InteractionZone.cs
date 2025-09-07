using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        transform.parent.gameObject.GetComponent<PlayerInteraction>().OnObjectTouched(other.gameObject, true);
    }

    private void OnTriggerExit(Collider other)
    {
        transform.parent.gameObject.GetComponent<PlayerInteraction>().OnObjectTouched(other.gameObject, false);
    }


    //{
    //}
}
