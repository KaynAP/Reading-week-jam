using UnityEngine;

[CreateAssetMenu(fileName = "CameraDataSO", menuName = "Hello, How Are You?/PC/CameraDataSO")]
public class CameraDataSO : ScriptableObject
{
    public Sprite cameraTexture;
    public SecurityCamRoom room;
}
