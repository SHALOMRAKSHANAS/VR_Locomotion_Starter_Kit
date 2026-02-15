using UnityEngine;

public class RotateAroundOwnAxis : MonoBehaviour
{
    [Tooltip("Axis of rotation in LOCAL space")]
    public Vector3 localAxis = Vector3.up;

    [Tooltip("Rotation speed (degrees per second)")]
    public float rotationSpeed = 10f;

    private Vector3 fixedPosition;

    void Start()
    {
        // Store original position
        fixedPosition = transform.position;
    }

    void Update()
    {
        // Ensure position never changes
        transform.position = fixedPosition;

        // Rotate around its own axis
        transform.Rotate(localAxis.normalized, rotationSpeed * Time.deltaTime, Space.Self);
    }
}
