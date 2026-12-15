using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

/// <summary>
/// Moves every particle of this system along a spline, so the current looks like one smooth stream.
/// A particle's age decides how far along the spline it is (born at the start, dies at the end).
/// Its random seed decides a fixed spot in the stream's cross-section, so the stream has width.
/// </summary>
[RequireComponent(typeof(ParticleSystem))]
public class SplineParticles : MonoBehaviour
{
    [SerializeField] private SplineContainer path;
    [SerializeField] private float speed = 2f;       // m/s, use the same value as the current ride
    [SerializeField] private float radius = 0.75f;   // half the width of the stream, in meters
    [SerializeField] private float wobble = 0.1f;    // gentle sideways drift, in meters

    private ParticleSystem system;
    private ParticleSystem.Particle[] particles;

    private void Awake()
    {
        system = GetComponent<ParticleSystem>();
        particles = new ParticleSystem.Particle[system.main.maxParticles];
    }

    private void Start()
    {
        // Lifetime = time to travel the whole spline, so particles move at exactly `speed`.
        float travelTime = path.CalculateLength() / speed;

        // Duration can only change while the system is stopped.
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = system.main;
        main.startLifetime = travelTime;
        main.duration = travelTime;   // with Prewarm on, the stream starts already full
        system.Play();
    }

    private void LateUpdate()
    {
        int count = system.GetParticles(particles);

        for (int i = 0; i < count; i++)
        {
            ParticleSystem.Particle p = particles[i];

            // 0 at birth, 1 at death: how far along the spline this particle is.
            float t = 1f - p.remainingLifetime / p.startLifetime;

            path.Evaluate(t, out float3 position, out float3 tangent, out float3 splineUp);
            Vector3 forward = math.normalize(tangent);
            Vector3 right = Vector3.Cross(splineUp, forward).normalized;
            Vector3 up = Vector3.Cross(forward, right);

            // A fixed spot in a circle around the spline, picked from the particle's own seed.
            float angle = Hash01(p.randomSeed) * Mathf.PI * 2f;
            float distance = Mathf.Sqrt(Hash01(p.randomSeed + 1u)) * radius;   // sqrt spreads them evenly
            float drift = Mathf.Sin(Time.time * 1.3f + angle * 3f) * wobble;

            Vector3 offset = right * (Mathf.Cos(angle) * distance + drift)
                           + up * (Mathf.Sin(angle) * distance);

            p.position = (Vector3)position + offset;
            p.velocity = forward * speed;   // only used so Stretched Billboard points along the flow
            particles[i] = p;
        }

        system.SetParticles(particles, count);
    }

    /// <summary>Turns a seed into a repeatable pseudo-random number between 0 and 1.</summary>
    private static float Hash01(uint x)
    {
        x ^= x >> 16;
        x *= 0x7feb352d;
        x ^= x >> 15;
        x *= 0x846ca68b;
        x ^= x >> 16;
        return x / (float)uint.MaxValue;
    }
}