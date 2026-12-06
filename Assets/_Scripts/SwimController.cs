using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SwimController : MonoBehaviour
{
    [SerializeField]
    private float swimSpeed;

    private Rigidbody rb;
    private Camera mainCamera;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void FixedUpdate()
    {
        if (Input.anyKey)
        {
            //print("CLICK");
            rb.AddForce(swimSpeed * Time.fixedDeltaTime * mainCamera.transform.forward, ForceMode.Acceleration);
        }
    }
}
