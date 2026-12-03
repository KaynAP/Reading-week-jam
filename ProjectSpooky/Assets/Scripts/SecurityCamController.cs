using System.Collections.Generic;
using UnityEngine;

public class SecurityCamController:MonoBehaviour
{
    public static SecurityCamController Instance;
    private Dictionary<SecurityCamRoom, Sprite> textures = new();
    public CameraDataLibrarySO cameraData;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        textures.Clear();
        textures = cameraData.GetCameraTextures();
    }

    public Sprite GetTexture(SecurityCamRoom room)
    {
        return textures[room];
    }
}
