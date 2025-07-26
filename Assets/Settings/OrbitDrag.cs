using UnityEngine;
using Cinemachine;

public class OrbitDrag : MonoBehaviour
{
    public CinemachineFreeLook freeLook;
    public float sensitivity = 0.1f;
    public int mouseButton = 1; // 1 = right mouse button

    public float xDefault = 90;
    public float yDefault = 90;
    
    public void OnEnable()
    {
        freeLook.m_XAxis.Value = xDefault;
        freeLook.m_YAxis.Value = yDefault;
    }

    void Update()
    {
        if (Input.GetMouseButton(mouseButton))
        {
            float deltaX = Input.GetAxis("Mouse X") * sensitivity;
            float deltaY = Input.GetAxis("Mouse Y") * sensitivity;

            freeLook.m_XAxis.Value += deltaX;
            freeLook.m_YAxis.Value -= deltaY * 0.01f;
        }
    }
}