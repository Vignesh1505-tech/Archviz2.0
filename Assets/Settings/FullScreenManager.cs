using UnityEngine;

public class FullScreenManager : MonoBehaviour
{
    private bool isFullScreen = false;

    public void ToggleFullScreen()
    {
#if UNITY_WEBGL
        isFullScreen = !Screen.fullScreen;
        Screen.fullScreen = isFullScreen;

        if (isFullScreen)
        {
            Screen.orientation = ScreenOrientation.LandscapeLeft;
        }
        else
        {
            Screen.orientation = ScreenOrientation.AutoRotation;
        }
#endif

#if UNITY_ANDROID || UNITY_IOS
        isFullScreen = !Screen.fullScreen;
        Screen.fullScreen = isFullScreen;

        if (isFullScreen)
        {
            Screen.orientation = ScreenOrientation.LandscapeLeft;
        }
        else
        {
            Screen.orientation = ScreenOrientation.AutoRotation;
        }
#endif
    }
}
