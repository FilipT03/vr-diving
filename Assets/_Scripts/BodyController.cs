using System;
using UnityEngine;

public class BodyController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform body;
    [SerializeField] private Camera camera;

    [Header("Parameters")]
    [SerializeField] private float angleThreshold;
    [SerializeField] private float maxAngle;
    [SerializeField] private float degreesPerSecond;

    private enum BodyState
    {
        Floating,
        Diving,
        Rotating,
        RotatingInstant,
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
            if (angleDif > maxAngle)
                state = BodyState.RotatingInstant;
            else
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
                MoveBodyYawTowardsCamera(degreesPerSecond);
                if (GetAngleDifference() < 5.0f)
                    state = BodyState.Floating;
                break;
            case BodyState.RotatingInstant:
                SnapToFOVEdge();
                state = BodyState.Rotating;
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

    private void MoveBodyYawTowardsCamera(float speed)
    {
        Vector3 eulerAngle = body.eulerAngles;
        eulerAngle.y = Mathf.MoveTowardsAngle(eulerAngle.y, camera.transform.eulerAngles.y, speed * Time.unscaledDeltaTime);
        body.eulerAngles = eulerAngle;
    }

    private void SnapToFOVEdge()
    {
        Vector3 eulerAngle = body.eulerAngles;
        float direction = Mathf.Sign(Mathf.DeltaAngle(camera.transform.eulerAngles.y, body.eulerAngles.y));
        eulerAngle.y = camera.transform.eulerAngles.y + direction * maxAngle;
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
