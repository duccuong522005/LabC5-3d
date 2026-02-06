using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Cài đặt Di chuyển")]
    public float speed = 6f;
    public float jumpHeight = 2f;
    public float gravity = -20f;

    [Header("Cài đặt Tương tác")]
    public float pushPower = 2.0f;     // Lực đẩy hộp
    public float conveyorSpeed = 3.0f; // Tốc độ bị băng chuyền đẩy

    [Header("Kiểm tra mặt đất")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Conveyor"))
        {
            if (hit.moveDirection.y < -0.3f)
            {
                Vector3 pushDirection = hit.transform.forward;

                controller.Move(pushDirection * conveyorSpeed * Time.deltaTime);
            }
        }

        Rigidbody body = hit.collider.attachedRigidbody;

        if (body != null && !body.isKinematic)
        {
            if (hit.moveDirection.y < -0.3f) return;

            Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
            body.linearVelocity = pushDir * pushPower;
        }
    }
}
