using UnityEngine;
using UnityEngine.EventSystems;

public class CameraLook : MonoBehaviour
{
    [Header("Sensitivity Settings")]
    public float mouseSensitivity = 1f;           // For PC
    public float touchSensitivity = 0.3f;         // For mobile – lower for better control

    [Header("Smoothing")]
    [Tooltip("Time (in seconds) it takes to smooth from one input to the next.")]
    public float smoothingTime = 0.1f;

    [Header("References")]
    public Transform playerBody;
    public RaycastMover raycastMover;

    [Header("Drag Settings")]
    [Tooltip("Max pixels moved to still count as a tap/click.")]
    public float dragThreshold = 0.1f;

    private float rotationX = 0f;
    private bool isDragging = false;
    private Vector2 dragStartPos;

    // Internal smoothing state
    private Vector2 currentDelta = Vector2.zero;
    private Vector2 deltaVelocity = Vector2.zero;



    void LateUpdate()
    {
        HandleMouseInput();
        HandleTouchInput();
    }

    void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(1)) // Right-click start
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;

            isDragging = true;
            dragStartPos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(1)) // Right-click stop
        {
            isDragging = false;
            currentDelta = Vector2.zero;
        }

        if (isDragging)
        {
            // 1) Read raw mouse delta
            Vector2 raw = new Vector2(
                Input.GetAxis("Mouse X"),
                Input.GetAxis("Mouse Y")
            ) * mouseSensitivity * Time.deltaTime * 100f;

            // 2) Smooth it over time
            Vector2 smoothed = Vector2.SmoothDamp(
                currentDelta,
                raw,
                ref deltaVelocity,
                smoothingTime
            );
            currentDelta = smoothed;

            float mouseX = smoothed.x;
            float mouseY = smoothed.y;

            // 3) Apply pitch (vertical) and yaw (horizontal)
            rotationX -= mouseY;
            rotationX = Mathf.Clamp(rotationX, -90f, 90f);

            transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
            playerBody.Rotate(Vector3.up * mouseX);
        }

        // Left-click as tap/click
        if (Input.GetMouseButtonUp(0))
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;

            if (Vector2.Distance(dragStartPos, Input.mousePosition) < dragThreshold)
                Click();
        }
    }

    void HandleTouchInput()
    {
        if (Input.touchCount != 1) return;
        Touch touch = Input.GetTouch(0);

        if (EventSystem.current.IsPointerOverGameObject(touch.fingerId)) return;

        if (touch.phase == TouchPhase.Began)
        {
            isDragging = true;
            dragStartPos = touch.position;
        }

        if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
        {
            if (Vector2.Distance(dragStartPos, touch.position) < dragThreshold)
                Click();

            isDragging = false;
            currentDelta = Vector2.zero;
        }

        if (!isDragging || touch.phase != TouchPhase.Moved) return;

        // 1) Read raw touch delta
        Vector2 raw = touch.deltaPosition * touchSensitivity * Time.deltaTime * 100f;

        // 2) Smooth it over time
        Vector2 smoothed = Vector2.SmoothDamp(
            currentDelta,
            raw,
            ref deltaVelocity,
            smoothingTime
        );
        currentDelta = smoothed;

        float deltaX = smoothed.x;
        float deltaY = smoothed.y;

        // 3) Apply pitch and yaw
        rotationX -= deltaY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);

        transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        playerBody.Rotate(Vector3.up * deltaX);
    }

    public void Click()
    {
        Debug.Log("Click action triggered");
#if UNITY_EDITOR
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
#else
        Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
#endif
        raycastMover.Click(ray);
    }

    public void ResetView()
    {
        rotationX = 0f;
        currentDelta = Vector2.zero;
        deltaVelocity = Vector2.zero;
        transform.localRotation = Quaternion.identity;
    }
}
