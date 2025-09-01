using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorAnimation : MonoBehaviour
{

    public Animator animator;
    private bool isOpen = false;
    private bool canInteract = false;



    // private void OnTriggerExit(Collider other)
    // {
    //   if (other.CompareTag("player"))
    // {
    //   animator.SetTrigger("Close");

    //}
    //}
    private void OnTriggerStay(Collider other)
    {
        // if (other.CompareTag("player"))
        //{
        //   animator.SetTrigger("Open");
        // }

        if (other.CompareTag("player"))
        {
            if (Input.GetKeyDown(KeyCode.O) && !isOpen)
            {
                animator.SetTrigger("Open");
                isOpen = true;
            }

            else if (Input.GetKeyDown(KeyCode.C) && isOpen)
            {
                animator.SetTrigger("Close");
                isOpen = false;
            }
        }
    }

  
  

}
