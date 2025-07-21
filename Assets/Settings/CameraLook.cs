// using UnityEngine;
// using UnityEngine.EventSystems;

// public class CameraLook : MonoBehaviour
// {
//     public float sensitivity = 5f;
//     public Transform playerBody;
//     public float dragThreshold = 5f;

//     float rotationX = 0f;
//     bool isDragging = false;
//     Vector2 dragStartPos;

//     public RaycastMover raycastMover;

//     void LateUpdate()
//     {
//         HandleMouseInput();
//         HandleTouchInput();
//     }

//     void HandleMouseInput()
//     {
//         if (Input.GetMouseButtonDown(0))
//         {
//             if (EventSystem.current.IsPointerOverGameObject())
//                 return;

//             isDragging = true;
//             dragStartPos = Input.mousePosition;
//         }

//         if (Input.GetMouseButtonUp(0))
//         {
//             if (Vector2.Distance(dragStartPos, Input.mousePosition) < dragThreshold)
//                 Click();

//             isDragging = false;
//         }

//         if (!isDragging)
//             return;

//         float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime * 100f;
//         float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime * 100f;

//         rotationX -= mouseY;
//         rotationX = Mathf.Clamp(rotationX, -90f, 90f);

//         transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
//         playerBody.Rotate(Vector3.up * mouseX);
//     }

//     void HandleTouchInput()
//     {
//         if (Input.touchCount != 1)
//             return;

//         Touch touch = Input.GetTouch(0);

//         if (EventSystem.current.IsPointerOverGameObject(touch.fingerId))
//             return;

//         if (touch.phase == TouchPhase.Began)
//         {
//             isDragging = true;
//             dragStartPos = touch.position;
//         }

//         if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
//         {
//             if (Vector2.Distance(dragStartPos, touch.position) < dragThreshold)
//                 Click();

//             isDragging = false;
//         }

//         if (!isDragging || touch.phase != TouchPhase.Moved)
//             return;

//         float deltaX = touch.deltaPosition.x * sensitivity * Time.deltaTime * 100f;
//         float deltaY = touch.deltaPosition.y * sensitivity * Time.deltaTime * 100f;

//         rotationX -= deltaY;
//         rotationX = Mathf.Clamp(rotationX, -90f, 90f);

//         transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
//         playerBody.Rotate(Vector3.up * deltaX);
//     }

//     public void Click()
//     {
//         Debug.Log("Click action triggered");

// #if UNITY_EDITOR
//         Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
// #else
//         Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
// #endif

//         raycastMover.Click(ray);
//     }
// }
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraLook : MonoBehaviour
{
    public float sensitivity = 1f;
    public Transform playerBody;
    public float dragThreshold = 5f;

    float rotationX = 0f;
    bool isDragging = false;
    Vector2 dragStartPos;

    public RaycastMover raycastMover;

    void LateUpdate()
    {
        HandleMouseInput();
        HandleTouchInput();
    }

    void HandleMouseInput()
    {
        // Right-click down to start dragging
        if (Input.GetMouseButtonDown(1)) // Right-click
        {
            if (EventSystem.current.IsPointerOverGameObject())
                return;

            isDragging = true;
            dragStartPos = Input.mousePosition;
        }

        // Right-click released
        if (Input.GetMouseButtonUp(1))
        {
            isDragging = false;
        }

        // Perform rotation if dragging with right click
        if (isDragging)
        {
            float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime * 100f;
            float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime * 100f;

            rotationX -= mouseY;
            rotationX = Mathf.Clamp(rotationX, -90f, 90f);

            transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
            playerBody.Rotate(Vector3.up * mouseX);
        }

        // Left-click for raycast interaction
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

        float deltaX = touch.deltaPosition.x * sensitivity * Time.deltaTime * 100f;
        float deltaY = touch.deltaPosition.y * sensitivity * Time.deltaTime * 100f;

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
