using System;
using UnityEngine;

public class BodyController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform body;
    [SerializeField] private Camera camera;

    [Header("Parameters")]
    [SerializeField] private float angleThreshold;
    [SerializeField] private float degreesPerSecond;

    private enum BodyState
    {
        Floating,
        Diving,
        Rotating,
        Frozen
    }
    private BodyState state, oldState;

    private void Awake()
    {
        if (body == null || camera == null)
        {
            Debug.LogError("BodyController missing references");
            this.enabled = false;
        }
    }

    private void Update()
    {
        UpdateState();
        HandleState();
    }

    private void UpdateState()
    {
        oldState = state;
        if (SwimController.Instance.IsSwimming)
        {
            state = BodyState.Diving;
            return;
        }
        else if (state == BodyState.Diving)
            state = BodyState.Floating; // remove Diving when not moving, default to Floating
        float angleDif = GetAngleDifference();
        if (angleDif > angleThreshold)
        {
            state = BodyState.Rotating;
            return;
        }
        
    }

    private void HandleState()
    {
        switch (state)
        {
            case BodyState.Diving:
                SetBodyYawToCamera();
                break;
            case BodyState.Rotating:
                MoveBodyYawTowardsCamera();
                if (GetAngleDifference() < 5.0f)
                    state = BodyState.Floating;
                break;
            default:
                break;
        }
    }

    private void SetBodyYawToCamera()
    {
        Vector3 eulerAngle = body.eulerAngles;
        eulerAngle.y = camera.transform.eulerAngles.y;
        body.eulerAngles = eulerAngle;
    }

    private void MoveBodyYawTowardsCamera()
    {
        Vector3 eulerAngle = body.eulerAngles;
        eulerAngle.y = Mathf.MoveTowardsAngle(eulerAngle.y, camera.transform.eulerAngles.y, degreesPerSecond * Time.deltaTime);
        body.eulerAngles = eulerAngle;
    }

    private float GetAngleDifference()
    {
        float angleDif = Mathf.Abs(
            Mathf.DeltaAngle(camera.transform.eulerAngles.y, body.eulerAngles.y
        ));
        return angleDif;
    }


}
