using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;
using static Unity.VisualScripting.Member;

public class SplineCurrent : MonoBehaviour
{
    [SerializeField] private SplineContainer spline;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float rampUpTime = 1.5f;
    [SerializeField] private float centerPull = 0.3f;
    [SerializeField] private float recaptureDelay = 0.5f;

    [SerializeField] private AudioSource currentSource;

    private Rigidbody rider;
    private SwimController swim;
    private float length;
    private float distance;
    private float rideTime;
    private float entrySpeed;
    private float lastExitTime = -10f;
    private Vector3 localOffset;
    private Vector3 driftVelocity;
    private Vector3 previousPosition;
    private Vector3 rideVelocity;


    public bool IsRiding => rider != null;

    private void Awake()
    {
        length = spline.CalculateLength();
    }

    private void OnTriggerStay(Collider other)
    {
        if (rider != null || Time.time - lastExitTime < recaptureDelay)
            return;
        if (!other.CompareTag("Player") || other.attachedRigidbody == null)
            return;

        SwimController swimmer = other.attachedRigidbody.GetComponent<SwimController>();
        if (swimmer != null && swimmer.IsSwimming)
            return;

        StartRide(other.attachedRigidbody, swimmer);
    }

    private void StartRide(Rigidbody body, SwimController swimmer)
    {
        Vector3 localPosition = spline.transform.InverseTransformPoint(body.position);
        SplineUtility.GetNearestPoint(spline.Spline, localPosition, out float3 _, out float nearestT);

        if (nearestT > 0.98f)
            return;

        Quaternion frame = FrameAt(nearestT, out Vector3 pathPosition);
        Quaternion worldToPath = Quaternion.Inverse(frame);

        localOffset = worldToPath * (body.position - pathPosition);
        Vector3 localVelocity = worldToPath * body.linearVelocity;
        entrySpeed = Mathf.Max(0f, localVelocity.z);
        driftVelocity = localVelocity - Vector3.forward * entrySpeed;

        rider = body;
        swim = swimmer;
        distance = nearestT * length;
        rideTime = 0f;
        previousPosition = body.position;
        rideVelocity = body.linearVelocity;
        rider.isKinematic = true;
    }

    private void Update()
    {
        Vector3 local = spline.transform.InverseTransformPoint(SwimController.Instance.transform.position);
        SplineUtility.GetNearestPoint(spline.Spline, local, out float3 nearest, out float _);
        currentSource.transform.position = spline.transform.TransformPoint(nearest);
    }

    private void FixedUpdate()
    {
        if (rider == null)
            return;

        if (swim != null && swim.IsSwimming)
        {
            EndRide();
            return;
        }

        float dt = Time.fixedDeltaTime;
        rideTime += dt;

        float ramp = Mathf.SmoothStep(0f, 1f, rideTime / rampUpTime);
        float currentSpeed = Mathf.Lerp(entrySpeed, speed, ramp);
        distance += currentSpeed * dt;
        float t = Mathf.Clamp01(distance / length);

        driftVelocity *= Mathf.Clamp01(1f - rider.linearDamping * dt);
        localOffset += driftVelocity * dt;
        localOffset = Vector3.MoveTowards(localOffset, Vector3.zero, centerPull * dt);

        Quaternion frame = FrameAt(t, out Vector3 pathPosition);
        Vector3 target = pathPosition + frame * localOffset;

        rider.MovePosition(target);
        rideVelocity = (target - previousPosition) / dt;
        previousPosition = target;

        if (t >= 1f)
            EndRide();
    }

    private void EndRide()
    {
        rider.isKinematic = false;
        rider.linearVelocity = rideVelocity;
        rider = null;
        swim = null;
        lastExitTime = Time.time;
    }

    private Quaternion FrameAt(float t, out Vector3 position)
    {
        spline.Evaluate(t, out float3 pos, out float3 tangent, out float3 up);
        position = pos;
        return Quaternion.LookRotation(tangent, up);
    }
}
