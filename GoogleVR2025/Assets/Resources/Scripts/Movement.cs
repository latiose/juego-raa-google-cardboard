using UnityEngine;

public class Movement : MonoBehaviour
{
    public CharacterController controller;
    public float speed = 3f;
    public float gravity = -9.81f;
    public float jumpHeight = 2f;

    private Vector3 velocity;
    private bool isGrounded = true;

    void Start()
    {
        controller.stepOffset = 0.5f;
        controller.slopeLimit = 45f;
    }

    void Update()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        Vector3 move = Vector3.zero;

#if UNITY_EDITOR || UNITY_STANDALONE
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        move = transform.right * x + transform.forward * z;

        if (Input.GetButtonDown("Jump") && isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

#else
        Transform cam = Camera.main.transform;
        Vector3 forward = cam.forward;
        forward.y = 0;
        forward.Normalize();


        if (Input.touchCount > 0 || Input.GetMouseButton(0))
            move = forward;
#endif
        controller.Move(move * speed * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
