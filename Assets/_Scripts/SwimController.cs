using System.Collections;
using System.Collections.Generic;
using TemplateScripts;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class SwimController : Singleton<SwimController>
{
    [SerializeField] private float swimSpeed;
    [SerializeField] private float turnSpeedModifier = 40f;
    [SerializeField] private float swimDeadzone = 0.1f;
    [SerializeField] private float turnDeadzone = 0.2f;
    [SerializeField] private Transform yawPivot;
    [SerializeField] private AudioSource swimSource;
    [SerializeField] private float swimVolume = 0.6f;

    private Rigidbody rb;
    private Camera mainCamera;
    private bool swimming, snapArmed;
    private InputAction swimAction, turnAction;

    public bool IsSwimming { get { return swimming; } }

    private bool snapTurning = true;
    public bool SnapTurning { get { return snapTurning; } set { snapTurning = value; } }
    private float turningStep = 30;
    public float TurningStep { get { return turningStep; } set { turningStep = value; } }
    private float turningSpeed = 1;
    public float TurningSpeed { get { return turningSpeed; } set { turningSpeed = value; } }

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        swimAction = InputSystem.actions.FindAction("Action");
        turnAction = InputSystem.actions.FindAction("Turn");
    }

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        float inputValue = swimAction.ReadValue<float>();
        swimming = inputValue > swimDeadzone;
        float lerped = Mathf.InverseLerp(swimDeadzone, 1f, inputValue);
        swimSource.volume = lerped * AudioManager.Instance.effectsVolume * swimVolume;
    }

    private void FixedUpdate()
    {
        HandleSwim();
        HandleTurning();
    }

    private void HandleSwim()
    {
        float swimValue = swimAction.ReadValue<float>();
        swimValue = Mathf.InverseLerp(swimDeadzone, 1f, swimValue);
        float force = swimSpeed * (swimValue * swimValue);
        rb.AddForce(force * mainCamera.transform.forward, ForceMode.Acceleration);
    }

    private void HandleTurning()
    {
        float x = turnAction.ReadValue<Vector2>().x;

        if (snapTurning)
        {
            // Input was below 0.3, allow another turn
            if (!snapArmed && Mathf.Abs(x) < 0.3f) snapArmed = true;
            if (snapArmed && Mathf.Abs(x) > 0.7f)
            {
                Turn(Mathf.Sign(x) * turningStep);
                snapArmed = false;
            }
        }
        else if (Mathf.Abs(x) > turnDeadzone)
        {
            Turn(x * turningSpeed * turnSpeedModifier * Time.deltaTime);
        }
    }

    private void Turn(float degrees)
        => yawPivot.Rotate(Vector3.up, degrees);
}
