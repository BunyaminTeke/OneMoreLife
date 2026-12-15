using UnityEngine;

public class PlayerMovements : MonoBehaviour
{

    [Header("Player Movements Settings")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float movementLimit = 9.5f;
    private Vector3 moveDirection;
    private Vector3 cameraForward;
    private Vector3 cameraRight;
    private Rigidbody rb;

    private PlayerLife playerLife;


    void Awake()
    {
        playerLife = GetComponent<PlayerLife>();
        rb = GetComponent<Rigidbody>();
        CalculateCameraDirections();
    }

    void Update()
    {
        ReadInput();
    }
    private void FixedUpdate()
    {
        HandleMove();

    }

    private void HandleMove()
    {
        if (playerLife.IsDead)
            return;

        Vector3 newPosition = rb.position + moveDirection * Time.fixedDeltaTime * moveSpeed;

        newPosition.x = Mathf.Clamp(newPosition.x, -movementLimit, movementLimit);
        newPosition.z = Mathf.Clamp(newPosition.z, -movementLimit, movementLimit);

        rb.MovePosition(newPosition);
 
    }

    private void CalculateCameraDirections()
    {
        cameraForward = cameraTransform.forward;
        cameraRight = cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();
    }

    private void ReadInput()
    {
        if (playerLife.IsDead)
            return;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        moveDirection = horizontal * cameraRight 
                    + vertical * cameraForward;

        moveDirection.Normalize();
    }
}
