using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenBag : MonoBehaviour
{
   public GameObject bagPanel;  // The inventory UI panel

    private bool isOpen = false;

    void Start()
    {
        bagPanel.SetActive(false); // Make sure it's hidden at start
    }

    // This function will be called when you click the Bag Button
    public void ToggleBag()
    {
        isOpen = !isOpen;
        bagPanel.SetActive(isOpen);
    }


}
