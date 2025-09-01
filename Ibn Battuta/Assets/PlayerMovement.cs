using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
  
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    public Transform cameraTransform;
    //public Animator animator;
    private Rigidbody rb;
    public Animator animator;

    //national items 
    public GameObject map1;
    public GameObject book1;
    public GameObject pen1;
    public GameObject water1;
    public GameObject compass1;
    public GameObject knife1;
    public GameObject key1;
    public GameObject money1;

    //true items
    public GameObject map;
    public GameObject book;
    public GameObject pen;
    public GameObject water;
    public GameObject compass;
    public GameObject knife;
    public GameObject key;
    public GameObject money;

    public GameObject winPanael;


    int collectedItems = 0;


    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }


    private void Update()
    {
        if(collectedItems == 8)
        {
            winPanael.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized;

        if (inputDir.magnitude >= 0.1f)
        {

            animator.SetTrigger("walk");
            // Direction relative to camera
            Vector3 camForward = cameraTransform.forward;
            Vector3 camRight = cameraTransform.right;

            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 moveDir = camForward * vertical + camRight * horizontal;

            // Move player
            rb.MovePosition(rb.position + moveDir *Time.fixedDeltaTime*moveSpeed);
           
            // Rotate towards move direction
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);

        //    animator.SetTrigger("Run");


        }
        else
        {
            animator.SetTrigger("idle");
        }
    }


    private void OnTriggerStay(Collider other)
    {

        if (other.CompareTag("Collect") && Input.GetKeyDown(KeyCode.F))
        {
            Destroy(other.gameObject);

            if (other.name == "BookObject")
            {
               

                book1.SetActive(false);
                book.SetActive(true);
                collectedItems++;

            }
            else if (other.name == "BottlesObject")
            {
                water1.SetActive(false);
                water.SetActive(true);
                collectedItems++;


            }
            else if (other.name == "key_low")
            {
                key1.SetActive(false);
                key.SetActive(true);
                collectedItems++;



            }
            else if (other.name == "MapObject")
            {
                map1.SetActive(false);
                map.SetActive(true);

                collectedItems++;

            }
            else if (other.name == "PenObject")
            {
                pen1.SetActive(false);
                pen.SetActive(true);

                collectedItems++;

            }
            else if (other.name == "CompassObject")
            {
                compass1.SetActive(false);
                compass.SetActive(true);

                collectedItems++;

            }
            else if (other.name == "money_bag")
            {
                money1.SetActive(false);
                money.SetActive(true);
                collectedItems++;

            }
            else if(other.name == "knifeObject")
            {
                knife1.SetActive(false);
                knife.SetActive(true);
                collectedItems++;


            }

        }
    }




}
