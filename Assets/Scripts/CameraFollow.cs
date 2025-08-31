using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    public GameObject target;
    public float smoothSpeed = 0.125f;
    public Vector3 offset;

    void FixedUpdate()
    {
        if (target != null)
        {
            Vector3 newPos = target.transform.position + offset;
            transform.position = Vector3.Lerp(transform.position, newPos, smoothSpeed);
        }
    }
}
