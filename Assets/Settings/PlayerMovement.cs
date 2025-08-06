using UnityEngine;
using UnityEngine.AI;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Speeds")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 10f;

    [Header("Input Smoothing")]
    [Tooltip("Secs to smooth raw Horizontal/Vertical axes.")]
    public float inputSmoothingTime = 0.1f;

    [Header("References")]
    public CharacterController controller;
    public NavMeshAgent navMeshAgent;   // (optional)

    [Header("Camera Control")]
    [Tooltip("Drag your FPSCamera component here (initially disabled).")]
    public GameObject fpsCamera;

    // — Smoothed input state —
    private Vector2 currentInput = Vector2.zero;
    private Vector2 inputVelocity = Vector2.zero;

    void Awake()
    {
        // Make extra sure it's off until we explicitly turn it on
        if (fpsCamera != null)
            fpsCamera.SetActive(false);
    }

    void Start()
    {
        // Now that the player is ready, turn the FPSCamera on
        if (fpsCamera != null)
            fpsCamera.SetActive(true);
    }

    void Update()
    {
        // — Smooth your raw input axes —
        float rawH = Input.GetAxis("Horizontal");
        float rawV = Input.GetAxis("Vertical");
        Vector2 raw = new Vector2(rawH, rawV);

        currentInput = Vector2.SmoothDamp(
            currentInput,
            raw,
            ref inputVelocity,
            inputSmoothingTime
        );

        // — Move the character —
        Vector3 forward = transform.forward; forward.y = 0f; forward.Normalize();
        Vector3 right = transform.right; right.y = 0f; right.Normalize();

        Vector3 move = forward * currentInput.y + right * currentInput.x;
        float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
        controller.Move(move * speed * Time.deltaTime);
    }
}
