using UnityEngine;
using UnityEngine.EventSystems;

public class CameraLook : MonoBehaviour
{
    [Header("Sensitivity Settings")]
    public float mouseSensitivity = 1f;           // For PC
    public float touchSensitivity = 0.3f;         // For mobile – lower for better control

    [Header("References")]
    public Transform playerBody;
    public RaycastMover raycastMover;

    [Header("Drag Settings")]
    public float dragThreshold = 0.1f;

    private float rotationX = 0f;
    private bool isDragging = false;
    private Vector2 dragStartPos;

    void LateUpdate()
    {
        HandleMouseInput();
        HandleTouchInput();
    }

    void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(1)) // Right-click start
        {
            if (EventSystem.current.IsPointerOverGameObject())
                return;

            isDragging = true;
            dragStartPos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(1)) // Right-click stop
        {
            isDragging = false;
        }

        if (isDragging)
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime * 100f;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime * 100f;

            rotationX -= mouseY;
            rotationX = Mathf.Clamp(rotationX, -90f, 90f);

            transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
            playerBody.Rotate(Vector3.up * mouseX);
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (EventSystem.current.IsPointerOverGameObject())
                return;

            if (Vector2.Distance(dragStartPos, Input.mousePosition) < dragThreshold)
                Click();
        }
    }

    void HandleTouchInput()
    {
        if (Input.touchCount != 1)
            return;

        Touch touch = Input.GetTouch(0);

        if (EventSystem.current.IsPointerOverGameObject(touch.fingerId))
            return;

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
        }

        if (!isDragging || touch.phase != TouchPhase.Moved)
            return;

        float deltaX = touch.deltaPosition.x * touchSensitivity * Time.deltaTime * 100f;
        float deltaY = touch.deltaPosition.y * touchSensitivity * Time.deltaTime * 100f;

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
}
