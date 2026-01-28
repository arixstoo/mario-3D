using UnityEngine;

public class CameraDebugger : MonoBehaviour
{
    void Update()
    {
        Camera[] cams = Camera.allCameras;
        Debug.Log("Enabled cameras count: " + cams.Length);

        foreach (var cam in cams)
        {
            Debug.Log(cam.name + " | enabled=" + cam.enabled + 
                      " | GO active=" + cam.gameObject.activeSelf);
        }
    }
}

