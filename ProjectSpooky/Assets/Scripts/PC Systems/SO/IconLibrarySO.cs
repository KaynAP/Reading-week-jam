using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IconLibrarySO", menuName = "HHRU/PC/IconLibrarySO")]
public class IconLibrarySO : ScriptableObject
{
    public List<IconSO> icons;

    public Dictionary<IconSO, WindowSO> GetDictionary()
    {
        Dictionary<IconSO, WindowSO> dict = new Dictionary<IconSO, WindowSO>();
        foreach(var icon in icons)
        {
            dict.Add(icon, icon.window);
        }
        return dict;
    }
}
