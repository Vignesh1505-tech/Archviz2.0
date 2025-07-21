using UnityEngine;

[RequireComponent(typeof(Camera))]
public class TopViewController : MonoBehaviour
{
    // ───────── References ─────────
    [Header("Mode switching")]
    [Tooltip("Root GameObject of the FPS controller or the component you want to disable")]
    public GameObject fpsPlayer;

    // ───────── Inspector fields ─────────
    [Header("Pivot / Start")]
    [Tooltip("Point to orbit around (leave blank = world origin)")]
    public Transform pivotTransform;
    public Vector3 pivotOffset = Vector3.zero;

    [Header("Rotation")]
    [Tooltip("Speed of orbit rotation using mouse drag")]
    public float orbitSpeed = 180f;

    [Tooltip("Minimum pitch angle in degrees (from top view)")]
    public float minPitchDeg = 15f;

    [Tooltip("Maximum pitch angle in degrees (toward side view, up to 75°)")]
    public float maxPitchDeg = 75f;

    [Header("Zoom")]
    [Tooltip("Speed of zoom using scroll wheel")]
    public float zoomSpeed = 10f;

    [Tooltip("Minimum zoom distance (closer)")]
    public float minZoom = 10f;

    [Tooltip("Maximum zoom distance (further)")]
    public float maxZoom = 80f;

    // ───────── Internal State ─────────
    private Camera cam;
    private Vector3 pivot;
    private Vector3 offset;

    // ───────── Unity Hooks ─────────
    void Start()
    {
        cam = GetComponent<Camera>();
        pivot = (pivotTransform ? pivotTransform.position : Vector3.zero) + pivotOffset;
        offset = transform.position - pivot;
        ClampPitch();
        transform.LookAt(pivot);
    }

    void Update()
    {
        if (pivotTransform) pivot = pivotTransform.position + pivotOffset;
        HandleZoom();
        HandleOrbit();
    }

    void OnEnable()
    {
        ToggleFps(false); // Disable FPS controller
    }

    void OnDisable()
    {
        ToggleFps(true); // Re-enable FPS controller
    }

    void ToggleFps(bool state)
    {
        if (fpsPlayer) fpsPlayer.SetActive(state);
    }

    // ───────── Zoom Logic ─────────
    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) < 0.0001f) return;

        if (cam.orthographic)
        {
            cam.orthographicSize = Mathf.Clamp(
                cam.orthographicSize - scroll * zoomSpeed,
                minZoom, maxZoom);
        }
        else
        {
            float dist = offset.magnitude;
            float newDist = Mathf.Clamp(dist - scroll * zoomSpeed, minZoom, maxZoom);
            offset = offset.normalized * newDist;
            transform.position = pivot + offset;
            transform.LookAt(pivot);
        }
    }

    // ───────── Orbit Logic ─────────
    void HandleOrbit()
    {
        if (!Input.GetMouseButton(0)) return;

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        // Rotate around Y axis (yaw)
        Quaternion yaw = Quaternion.AngleAxis(
            mouseX * orbitSpeed * Time.deltaTime,
            Vector3.up);
        offset = yaw * offset;

        // Tilt (pitch)
        if (Mathf.Abs(mouseY) > 0.0001f)
        {
            Vector3 right = Vector3.Cross(Vector3.up, offset).normalized;
            Quaternion pitch = Quaternion.AngleAxis(
                -mouseY * orbitSpeed * Time.deltaTime,
                right);

            Vector3 potentialOffset = pitch * offset;

            float pitchFromUp = Vector3.Angle(potentialOffset.normalized, Vector3.up);
            float minPitch = 90f - maxPitchDeg;
            float maxPitch = 90f - minPitchDeg;

            if (pitchFromUp >= minPitch && pitchFromUp <= maxPitch)
            {
                offset = potentialOffset;
            }
        }

        transform.position = pivot + offset;
        transform.LookAt(pivot);
    }

    // ───────── Initial Pitch Clamp ─────────
    void ClampPitch()
    {
        float pitchFromUp = Vector3.Angle(offset.normalized, Vector3.up);
        float minPitch = 90f - maxPitchDeg;
        float maxPitch = 90f - minPitchDeg;

        if (pitchFromUp < minPitch || pitchFromUp > maxPitch)
        {
            float clamped = Mathf.Clamp(pitchFromUp, minPitch, maxPitch);
            float delta = clamped - pitchFromUp;
            Vector3 right = Vector3.Cross(Vector3.up, offset).normalized;
            offset = Quaternion.AngleAxis(delta, right) * offset;
        }
    }
}
