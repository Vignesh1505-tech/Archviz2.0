using UnityEngine;
using Cinemachine;

public class FreeLookZoom : MonoBehaviour
{
    public float ZoomSpeed = 10f;
    public float DefaultFOV = 40;
    public float MinFOV = 15f;
    public float MaxFOV = 60f;

    public CinemachineFreeLook freeLookCam;

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        freeLookCam.m_Lens.FieldOfView = Mathf.Clamp(
            freeLookCam.m_Lens.FieldOfView - scroll * ZoomSpeed,
            MinFOV,
            MaxFOV
        );
    }

    public void OnEnable()
    {
        freeLookCam.m_Lens.FieldOfView = DefaultFOV;
    }
}
