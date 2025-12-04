using UnityEngine;

public class PropellerSpin : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 1000f;
    [SerializeField] private Vector3 rotationAxis = Vector3.forward;
    [SerializeField] private bool rotateOnStart = true;

    private bool isRotating = false;

    void Start()
    {
        if (rotateOnStart)
        {
            StartRotation();
        }
    }

    void Update()
    {
        if (isRotating)
        {
            // Rotate the propeller
            transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
        }
    }

    public void StartRotation()
    {
        isRotating = true;
    }

    public void StopRotation()
    {
        isRotating = false;
    }

    public void SetRotationSpeed(float newSpeed)
    {
        rotationSpeed = newSpeed;
    }

    public void ToggleRotation()
    {
        isRotating = !isRotating;
    }
}