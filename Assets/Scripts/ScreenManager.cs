using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    void Update()
    {
        // Exit fullscreen when pressing Escape
        if (Input.GetKeyDown(KeyCode.Escape) && Screen.fullScreen)
        {
            Screen.fullScreen = false;
            Debug.Log("Exited fullscreen mode.");
        }
    }

    // Call this from a UI button to enter fullscreen mode
    public void SetFullScreen()
    {
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow; // Or use FullScreenMode.ExclusiveFullScreen
        Screen.fullScreen = true;
        Debug.Log("Fullscreen mode activated.");
    }

    // Optional toggle method (call from a toggle button if needed)
    public void ToggleFullScreen()
    {
        Screen.fullScreen = !Screen.fullScreen;
        Debug.Log("Fullscreen toggled: " + Screen.fullScreen);
    }
}
