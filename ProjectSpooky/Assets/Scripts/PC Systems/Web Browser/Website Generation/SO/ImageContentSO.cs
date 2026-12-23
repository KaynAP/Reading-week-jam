using System;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ImageContentSO", menuName = "Hello, How Are You?/PC/Website Generation/ImageContentSO")]
public class ImageContentSO : ScriptableObject
{
    public List<ImagePostData> images;

    public Dictionary<int, ImagePostData> GetImageContentLibrary()
    {
        Dictionary<int, ImagePostData> imageData = new Dictionary<int, ImagePostData>();

        for (int i = 0; i < images.Count; i++)
        {
            imageData.Add(i, images[i]);
        }
        return imageData;
    }
}

[Serializable]
public class ImagePostData
{
    public Sprite image;
    public string caption;
}
