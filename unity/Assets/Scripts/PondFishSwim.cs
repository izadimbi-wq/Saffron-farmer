using UnityEngine;

public class PondFishSwim : MonoBehaviour
{
    private Vector3 center;
    private float radiusX;
    private float radiusZ;
    private float speed;
    private float phase;
    private Transform tail;

    public void Initialize(Vector3 swimCenter, float xRadius, float zRadius, float swimSpeed, float startPhase)
    {
        center = swimCenter;
        radiusX = xRadius;
        radiusZ = zRadius;
        speed = swimSpeed;
        phase = startPhase;
        var tailObject = transform.Find("Fish tail");
        if (tailObject) tail = tailObject;
    }

    private void Update()
    {
        float t = Time.time * speed + phase;
        Vector3 next = center + new Vector3(
            Mathf.Cos(t) * radiusX,
            Mathf.Sin(t * 1.7f) * 0.12f,
            Mathf.Sin(t) * radiusZ
        );
        Vector3 direction = next - transform.position;
        if (direction.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(new Vector3(direction.x, 0f, direction.z)),
                Time.deltaTime * 2.5f
            );
        transform.position = next;
        if (tail)
            tail.localRotation = Quaternion.Euler(0f, Mathf.Sin(Time.time * 5f + phase) * 24f, 0f);
    }
}
