//using UnityEngine;
//using UnityEngine.InputSystem;

//public class Player_Movment : MonoBehaviour
//{
//    public Animator animator;
//    private float moveZ;
//    private float moveX;
//    public Joystick Joystick;

//    private void Start()
//    {
//        animator = GetComponent<Animator>();
//    }

//    void Update()
//    {
//        moveZ = Input.GetAxis("Vertical"); // W (1) and S (-1)
//        moveX = Input.GetAxis("Horizontal"); // D (1) and A (-1)

//        bool forward = Input.GetKey("w");
//        bool backward = Input.GetKey("s");
//        bool left = Input.GetKey("a");
//        bool right = Input.GetKey("d");

//        // Check if any movement key is pressed
//        bool isMoving = forward || backward || left || right;

//        // Set the animation parameter
//        animator.SetBool("isMoving", isMoving);

//        // Move the character based on the key pressed
//        if (forward)
//        {
//            transform.Translate(Vector3.forward * 2f * Time.deltaTime * moveZ);
//        }
//        if (backward)
//        {
//            transform.Translate(Vector3.back * 2f * Time.deltaTime * Mathf.Abs(moveZ));
//        }
//        if (left)
//        {
//            transform.Translate(Vector3.left * 2f * Time.deltaTime * Mathf.Abs(moveX));
//        }
//        if (right)
//        {
//            transform.Translate(Vector3.right * 2f * Time.deltaTime * moveX);
//        }

//        // Change direction based on movement
//        if (forward || backward || left || right)
//        {
//            Vector3 movementDirection = new Vector3(moveX, 0, moveZ).normalized;
//            if (movementDirection != Vector3.zero)
//            {
//                Quaternion targetRotation = Quaternion.LookRotation(movementDirection);
//                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
//            }
//        }
//    }
//}



using UnityEngine;

public class Player_Movment : MonoBehaviour
{
    public Animator animator;
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // 1. Get Input
        float moveX = Input.GetAxisRaw("Horizontal"); // A/D
        float moveZ = Input.GetAxisRaw("Vertical");   // W/S

        // 2. Calculate Direction
        // This direction is relative to the WORLD (X and Z axis)
        Vector3 movementDirection = new Vector3(moveX, 0, moveZ).normalized;

        // 3. Check if we are moving
        bool isMoving = movementDirection.magnitude > 0.1f;
        animator.SetBool("isMoving", isMoving);

        if (isMoving)
        {
            // 4. Handle Rotation
            // Rotate the character to look at the direction of keys pressed
            Quaternion targetRotation = Quaternion.LookRotation(movementDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // 5. Handle Movement
            // We move along the WORLD direction (movementDirection) 
            // NOT the character's local forward
            transform.Translate(movementDirection * moveSpeed * Time.deltaTime, Space.World);
        }
    }
}