using UnityEngine;
using Cinemachine;

public class FreeLookZoom : MonoBehaviour
{
    public float ZoomSpeed = 10f;
    public float DefaultFOV = 40f;
    public float MinFOV = 15f;
    public float MaxFOV = 60f;

    public CinemachineFreeLook freeLookCam;

    private float prevPinchDist = 0f;

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        HandleMouseZoom();
#elif UNITY_IOS || UNITY_ANDROID
        HandlePinchZoom();
#endif
    }

    void HandleMouseZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            freeLookCam.m_Lens.FieldOfView = Mathf.Clamp(
                freeLookCam.m_Lens.FieldOfView - scroll * ZoomSpeed,
                MinFOV,
                MaxFOV
            );
        }
    }

    void HandlePinchZoom()
    {
        if (Input.touchCount == 2)
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);

            // Positions of the touches in each frame
            Vector2 touch0PrevPos = touch0.position - touch0.deltaPosition;
            Vector2 touch1PrevPos = touch1.position - touch1.deltaPosition;

            // Distances between touches
            float prevTouchDeltaMag = (touch0PrevPos - touch1PrevPos).magnitude;
            float currentTouchDeltaMag = (touch0.position - touch1.position).magnitude;

            float deltaMagDiff = currentTouchDeltaMag - prevTouchDeltaMag;

            // Apply zoom
            freeLookCam.m_Lens.FieldOfView = Mathf.Clamp(
                freeLookCam.m_Lens.FieldOfView - deltaMagDiff * ZoomSpeed * 0.01f,
                MinFOV,
                MaxFOV
            );
        }
    }

    void OnEnable()
    {
        if (freeLookCam != null)
            freeLookCam.m_Lens.FieldOfView = DefaultFOV;
    }
}
