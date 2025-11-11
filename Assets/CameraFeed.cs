using UnityEngine;
using UnityEngine.UI;

public class CameraFeed : MonoBehaviour
{
    public RawImage display;
    public int deviceIndex = 0;

    private WebCamTexture webcam;

    void Start()
    {
        for (int i = 0; i < WebCamTexture.devices.Length; i++)
        {
            Debug.Log($"[CameraFeed] {i}: {WebCamTexture.devices[i].name}");
        }

        if (WebCamTexture.devices.Length == 0)
        {
            Debug.LogError("ƒJƒƒ‰‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñ");
            return;
        }

        var device = WebCamTexture.devices[Mathf.Clamp(deviceIndex, 0, WebCamTexture.devices.Length - 1)];
        webcam = new WebCamTexture(device.name);
        display.texture = webcam;
        webcam.Play();
    }

    void OnDestroy()
    {
        if (webcam != null)
            webcam.Stop();
    }
}
