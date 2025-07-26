using TMPro;
using UnityEngine;

public class TopviewLabel : MonoBehaviour
{
    public enum OrientationMode
    {
        LookNegativeUpForward,
        LookForwardUp,
        LookUpForward,
        LookCameraForwardWorldUp,
        LookCameraForwardCameraUp
    }

    public OrientationMode orientationMode = OrientationMode.LookCameraForwardWorldUp;

    public string LabelName = $"BALCONY: 20'7\" X 4'1\"";
    public TextMeshProUGUI textMeshPro;

    public GameObject targetObject;
    public Vector3 Offset;

    void Awake()
    {
        textMeshPro.text = LabelName;

        if (targetObject != null)
        {
            transform.position = targetObject.transform.position + Offset;
        }
    }

    void Update()
    {
        Transform cam = Camera.main.transform;

        switch (orientationMode)
        {
            case OrientationMode.LookNegativeUpForward:
                transform.rotation = Quaternion.LookRotation(-cam.up, cam.forward);
                break;
            case OrientationMode.LookForwardUp:
                transform.rotation = Quaternion.LookRotation(cam.forward, cam.up);
                break;
            case OrientationMode.LookUpForward:
                transform.rotation = Quaternion.LookRotation(Vector3.up, cam.forward);
                break;
            case OrientationMode.LookCameraForwardWorldUp:
                transform.rotation = Quaternion.LookRotation(cam.forward, Vector3.up);
                break;
            case OrientationMode.LookCameraForwardCameraUp:
                transform.rotation = Quaternion.LookRotation(cam.forward, cam.up);
                break;
        }
    }
}
