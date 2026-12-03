using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WindowSO", menuName = "HHRU/PC/WindowSO")]
public class WindowSO : ScriptableObject
{
    public List<IconSO> icons;
}
