using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorWardrobeInteraction : MonoBehaviour
{
    public Animator animator1;
    public Animator animator2;

    private bool isOpen = false;

    // Start is called before the first frame update
    private void OnTriggerStay(Collider other)
    {

        if (other.CompareTag("player"))
        {
            if (Input.GetKeyDown(KeyCode.O) && !isOpen)
            {
                animator1.SetTrigger("Open");
                animator2.SetTrigger("Open");
                isOpen = true;
            }

            else if (Input.GetKeyDown(KeyCode.C) && isOpen)
            {
                animator1.SetTrigger("Close");
                animator2.SetTrigger("Close");
                isOpen = false;
            }
        }
    }


}
