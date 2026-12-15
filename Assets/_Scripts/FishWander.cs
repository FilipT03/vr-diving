using UnityEngine;

public class FishWander : MonoBehaviour
{
    [SerializeField] private BoxCollider area;   
    [SerializeField] private Vector2 speedRange = new(0.4f, 0.9f);
    [SerializeField] private float turnSpeed = 1.5f;

    private Vector3 target;
    private float speed;

    private void Start()
    {
        speed = Random.Range(speedRange.x, speedRange.y);

        Animator animator = GetComponentInChildren<Animator>();
        if (animator != null)
            animator.speed = Random.Range(0.8f, 1.2f);

        PickTarget();
    }

    private void Update()
    {
        Vector3 toTarget = target - transform.position;
        if (toTarget.sqrMagnitude < 0.5f)
        {
            PickTarget();
            return;
        }

        Quaternion look = Quaternion.LookRotation(toTarget);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
        transform.position += transform.forward * (speed * Time.deltaTime);
    }

    private void PickTarget()
    {
        Bounds b = area.bounds;
        target = new Vector3(
            Random.Range(b.min.x, b.max.x),
            Random.Range(b.min.y, b.max.y),
            Random.Range(b.min.z, b.max.z));
    }
}