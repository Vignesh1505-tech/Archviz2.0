using UnityEngine;

public class BackgroundController : MonoBehaviour
{
    bool _UseColor = false;
    public bool UseColor
    {
        get
        {
            return _UseColor;
        }
        set
        {
            if (_UseColor != value)
            {
                _UseColor = value;

                if (cam != null)
                {
                    if (value)
                    {
                        cam.clearFlags = CameraClearFlags.SolidColor;
                        cam.backgroundColor = color;
                    }
                    else
                    {
                        cam.clearFlags = CameraClearFlags.Skybox;
                    }
                }
            }
        }
    }

    public Color color;
    public Camera cam;

// #if UNITY_EDITOR
//     public bool UseColorEditor = false;

//     [ContextMenu("Update")]
//     void Update()
//     {
//         UseColor = UseColorEditor;
//     }
// #endif
}
