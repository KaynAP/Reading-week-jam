using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "TextContentSO", menuName = "Hello, How Are You?/PC/Website Generation/TextContentSO")]

public class TextContentSO:ScriptableObject
{
    public List<string> posts;

    public Dictionary<int, string> GetTextContentLibrary()
    {
        Dictionary<int, string> textData = new Dictionary<int, string>();

        for (int i = 0; i < posts.Count; i++)
        {
            textData.Add(i, posts[i]);
        }
        return textData;
    }
}
