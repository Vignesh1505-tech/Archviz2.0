using UnityEngine;

public class FreelookMovement : MonoBehaviour
{
    public Transform Target;
    public Vector3 StartingPosition;
    public Vector3 SouthWestBorder;
    public Vector3 NorthEastBorder;
    public float MoveSpeed = 5f;

    private Transform cam;
    private Vector3 targetPosition;

    void Start()
    {
        cam = Camera.main.transform;
        targetPosition = StartingPosition;
        Target.position = targetPosition;
    }

    void Update()
    {
        // float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 forward = cam.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 right = cam.right;
        right.y = 0;
        right.Normalize();

        Vector3 moveDir = (forward * vertical
        // + right * horizontal
        ) * MoveSpeed * Time.deltaTime;

        targetPosition += moveDir;
        ClampPosition();
        Target.position = targetPosition;
    }

    void ClampPosition()
    {
        targetPosition.x = Mathf.Clamp(targetPosition.x, SouthWestBorder.x, NorthEastBorder.x);
        targetPosition.z = Mathf.Clamp(targetPosition.z, SouthWestBorder.z, NorthEastBorder.z);
    }

    public void OnEnable()
    {
        targetPosition = StartingPosition;
        ClampPosition();
        Target.position = targetPosition;
    }
}
