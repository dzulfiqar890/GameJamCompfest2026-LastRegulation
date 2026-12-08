using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 1000f;
    [SerializeField] private float sprintSpeed = 1500f;
    [SerializeField] private KeyCode sprintKey = KeyCode.LeftShift;

    [Header("Gravity & Grounding")]
    [SerializeField] private float gravity = -30f;
    [SerializeField] private float groundedGravity = -5f; // Constant small downward force
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 2.0f;
    [SerializeField] private LayerMask groundLayer = ~0;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    private bool canMove = true;
    public bool CanMove => canMove;

    [Header("Camera Diagnostics")]
    [SerializeField] private float targetCameraHeight = 8.0f;
    [SerializeField] private bool autoEnforceCameraHeight = false;

    private Transform cameraTransform;
    private float nextLogTime = 0f;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        
        // Auto-fix LayerMask if set to 'Nothing'
        if (groundLayer.value == 0)
        {
            groundLayer = ~0;
            Debug.Log("[PlayerMovement] groundLayer was 'Nothing'. Automatically set to 'Everything'.");
        }
    }

    private void Start()
    {
        cameraTransform = GetComponentInChildren<Camera>()?.transform;
        if (cameraTransform != null)
        {
            Debug.Log($"[PlayerMovement] Camera detected at local position: {cameraTransform.localPosition}");
        }
        else
        {
            Debug.LogWarning("[PlayerMovement] No camera found as child of Player!");
        }
    }

    private void Update()
    {
        CheckGround();

        if (canMove)
        {
            Move();
        }

        ApplyGravity();
        DiagnoseCamera();
    }

    private void CheckGround()
    {
        float scaleY = Mathf.Max(1f, transform.lossyScale.y);
        float scaledGroundDistance = groundDistance * scaleY;

        // Method 1: Native CharacterController grounded check
        bool nativeGrounded = controller.isGrounded;

        // Method 2: Raycast downward from controller center scaled
        Vector3 rayOrigin = transform.position + Vector3.Scale(controller.center, transform.lossyScale);
        float rayDistance = ((controller.height * scaleY) / 2f) + scaledGroundDistance;
        bool rayGrounded = false;

        if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, rayDistance, groundLayer, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider != controller && !hit.collider.transform.IsChildOf(transform))
            {
                rayGrounded = true;
            }
        }

        // Method 3: Sphere check at feet scaled
        Vector3 checkPos = (groundCheck != null) 
            ? groundCheck.position 
            : transform.position + Vector3.Scale(controller.center, transform.lossyScale) - new Vector3(0, (controller.height * scaleY) / 2f, 0);

        bool sphereGrounded = false;
        Collider[] colliders = Physics.OverlapSphere(checkPos, scaledGroundDistance, groundLayer, QueryTriggerInteraction.Ignore);
        foreach (var col in colliders)
        {
            if (col != controller && !col.transform.IsChildOf(transform))
            {
                sphereGrounded = true;
                break;
            }
        }

        // Combine all checks
        isGrounded = nativeGrounded || rayGrounded || sphereGrounded;
    }

    private void Move()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 direction = transform.right * horizontal + transform.forward * vertical;
        direction.Normalize();

        float speed = Input.GetKey(sprintKey) ? sprintSpeed : walkSpeed;
        controller.Move(direction * speed * Time.deltaTime);
    }

    private void ApplyGravity()
    {
        float scaleY = Mathf.Max(1f, transform.lossyScale.y);

        if (isGrounded && velocity.y < 0)
        {
            // Scale grounded gravity with player transform scale
            velocity.y = groundedGravity * scaleY;
        }
        else
        {
            // Accumulate gravity when in air
            velocity.y += (gravity * scaleY) * Time.deltaTime;
            velocity.y = Mathf.Max(velocity.y, -1000f * scaleY);
        }

        // Always call Move so CharacterController collision engine stays active
        controller.Move(velocity * Time.deltaTime);
    }

    private void DiagnoseCamera()
    {
        if (cameraTransform == null) return;

        if (Time.time > nextLogTime)
        {
            Debug.Log($"[PlayerDiagnostics] Player World Y = {transform.position.y:F3} | Camera Local Y = {cameraTransform.localPosition.y:F3} | Grounded = {isGrounded} (native:{controller.isGrounded})");
            nextLogTime = Time.time + 2f;
        }

        if (autoEnforceCameraHeight && cameraTransform.localPosition.y < 0.5f)
        {
            Vector3 pos = cameraTransform.localPosition;
            pos.y = targetCameraHeight;
            cameraTransform.localPosition = pos;
        }
    }

    public void EnableMovement(bool value)
    {
        canMove = value;
    }
}