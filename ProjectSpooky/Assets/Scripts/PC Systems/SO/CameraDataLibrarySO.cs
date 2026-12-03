using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CameraDataLibrarySO", menuName = "Hello, How Are You?/PC/CameraDataLibrarySO")]
public class CameraDataLibrarySO : ScriptableObject
{
    public List<CameraDataSO> cameraData;   

    public Dictionary<SecurityCamRoom, Sprite> GetCameraTextures()
    {
        Dictionary<SecurityCamRoom, Sprite> textures = new Dictionary<SecurityCamRoom, Sprite>();
        foreach(var c in cameraData)
        {
            textures.Add(c.room, c.cameraTexture);
        }

        return textures;
    }
}
