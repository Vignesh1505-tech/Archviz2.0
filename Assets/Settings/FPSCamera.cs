using UnityEngine;
using Cinemachine;

[RequireComponent(typeof(CinemachineVirtualCamera))]
public class FPSCamera : MonoBehaviour
{
    [Header("Follow Target")]
    [Tooltip("The head‐position Transform the camera will follow & look at.")]
    public Transform Target;
    public float positionLerpSpeed = 10f;
    public float rotationLerpSpeed = 10f;

    [Header("Zoom Settings")]
    [Tooltip("How fast scroll/pinch changes the target FOV.")]
    public float zoomSpeed = 10f;
    [Tooltip("Most zoomed‐in FOV.")]
    public float minFOV = 15f;
    [Tooltip("Most zoomed‐out FOV.")]
    public float maxFOV = 60f;
    [Tooltip("Seconds to smooth from current FOV to target FOV.")]
    public float smoothTime = 0.1f;

    [Header("References")]
    [Tooltip("Your Cinemachine Virtual Camera component.")]
    public CinemachineVirtualCamera vcam;

    // Internal state
    private float targetFOV;
    private float fovVelocity;

    // Remember the default FOV
    private float initialFOV;

    void Awake()
    {
        // Grab the VCam if you forgot to assign it
        if (vcam == null)
            vcam = GetComponent<CinemachineVirtualCamera>();

        // Wire up follow & look
        if (Target != null)
        {
            vcam.Follow = Target;
            vcam.LookAt = Target;
        }

        // Initialize our target FOV from the VCam’s lens
        targetFOV = vcam.m_Lens.FieldOfView;
        initialFOV = targetFOV;
    }

    void Update()
    {
        // 1) Read input & update targetFOV
        HandleZoom();

        // 2) Smooth-damp the VCam’s actual FOV toward targetFOV
        var lens = vcam.m_Lens;
        lens.FieldOfView = Mathf.SmoothDamp(
            lens.FieldOfView,
            targetFOV,
            ref fovVelocity,
            smoothTime
        );
        vcam.m_Lens = lens;
    }

    void LateUpdate()
    {
        // Follow the Target as before...
        transform.position = Vector3.Lerp(
            transform.position,
            Target.position,
            Time.deltaTime * positionLerpSpeed
        );
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Target.rotation,
            Time.deltaTime * rotationLerpSpeed
        );
    }

    void HandleZoom()
    {
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        // Mouse wheel on PC/Web
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
            targetFOV -= scroll * zoomSpeed;
#endif
#if UNITY_IOS || UNITY_ANDROID  || UNITY_WEBGL
        // Pinch on mobile
        if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0), t1 = Input.GetTouch(1);
            Vector2 prev0 = t0.position - t0.deltaPosition;
            Vector2 prev1 = t1.position - t1.deltaPosition;
            float prevDist = Vector2.Distance(prev0, prev1);
            float currDist = Vector2.Distance(t0.position, t1.position);
            float delta = currDist - prevDist;
            targetFOV -= delta * zoomSpeed * 0.01f;
        }
#endif
        // Clamp into your allowed range
        targetFOV = Mathf.Clamp(targetFOV, minFOV, maxFOV);
    }

    /// <summary>
    /// Call this whenever you switch *back* into First-Person view.
    /// Resets zoom and makes the camera face forward.
    /// </summary>
    public void ResetView()
    {
        // Reset zoom
        targetFOV = initialFOV;
        fovVelocity = 0f;
        var lens = vcam.m_Lens;
        lens.FieldOfView = initialFOV;
        vcam.m_Lens = lens;

        // Reset orientation to face straight ahead
        transform.rotation = Target.rotation;
    }
}
