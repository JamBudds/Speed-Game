using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -9.8f;

    [SerializeField] private Transform camera;

    private CharacterController controls;
    private Vector2 moveInput;
    private Vector3 velocity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controls = GetComponent<CharacterController>();      
        camera = Camera.main.transform;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        Debug.Log($"Move Input: (moveInput)");
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        Debug.Log($"Jumping (context.performed) - Is Grounded: {controls.isGrounded}");
        if (context.performed && controls.isGrounded)
        {
            Debug.Log("We are supposed to jump");
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    private void Awake()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 camForward = camera.forward;
        Vector3 camRight = camera.right;

        // Ignore camera tilt so player doesn't move into the ground
        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 move = camForward * moveInput.y +
                       camRight * moveInput.x;

        //turn the player model
        if (move != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                10f * Time.deltaTime
            );
        }

        controls.Move(move * speed * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        controls.Move(velocity * Time.deltaTime);
    }
}
