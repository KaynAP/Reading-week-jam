using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HomeSecurityCameraViewWindow : Window
{
    [SerializeField] private CameraDataLibrarySO cameraDataLibrary;
    [SerializeField] private Image cameraView;
    public override void OnClose()
    {
    }

    public override void OnFocus()
    {
    }

    public override void OnOpen()
    {
    
    }

    public override void OnUnfocus()
    {
    }

    public void LoadCamera(SecurityCamRoom room)
    {
        cameraView.sprite = SecurityCamController.Instance.GetTexture(room);
    }
}
