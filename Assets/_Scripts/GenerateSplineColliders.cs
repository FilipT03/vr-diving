using UnityEngine;
using UnityEngine.Splines;

public class GenerateSplineColliders : MonoBehaviour
{
    [SerializeField] private SplineContainer spline;
    [SerializeField] private float segments = 50;
    [SerializeField] private float radius = 1.2f;


    private void Awake()
    {
        for (int i = 0; i <= segments; i++)
        {
            float t = i / segments;
            Vector3 position = spline.EvaluatePosition(t);
            SphereCollider collider = gameObject.AddComponent<SphereCollider>();
            collider.radius = radius;
            Vector3 localPosition = transform.InverseTransformPoint(position);
            collider.center = localPosition;
            collider.isTrigger = true;
        }
    }
}
