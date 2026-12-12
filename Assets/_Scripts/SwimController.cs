using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class SwimController : Singleton<SwimController>
{
    [SerializeField]
    private float swimSpeed;

    private Rigidbody rb;
    private Camera mainCamera;
    private bool swimming;

    public bool IsSwimming { get { return swimming; } }

    private InputAction swimAction;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        swimAction = InputSystem.actions.FindAction("Action");
    }

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        swimming = swimAction.IsPressed();
    }

    private void FixedUpdate()
    {

        if (swimAction.ReadValue<float>() >= 0.5f)
        {
            rb.AddForce(swimSpeed * Time.fixedDeltaTime * mainCamera.transform.forward, ForceMode.Acceleration);
        }
    }
}
