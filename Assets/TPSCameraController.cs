using UnityEngine;

public class TPSCameraController : MonoBehaviour
{
    public Transform target; // The boy character to follow
    public float distance = 5f; // Distance from the target
    public float height = 2f; // Height of the camera
    public float rotationSpeed = 5f; // Speed of camera rotation

    private float currentRotationAngle = 0f; // Current rotation angle around the target

    void LateUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("No target assigned for the camera.");
            return;
        }

        // Get mouse input for camera rotation
        float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
        currentRotationAngle += mouseX;

        // Calculate the camera's position based on the target's position, distance, and height
        Vector3 offset = new Vector3(0, height, -distance);
        Quaternion rotation = Quaternion.Euler(0, currentRotationAngle, 0);
        Vector3 desiredPosition = target.position + rotation * offset;

        // Smoothly move the camera to the desired position
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * rotationSpeed);

        // Make the camera look at the target
        transform.LookAt(target);
    }
}
