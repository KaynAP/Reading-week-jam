using System;
using UnityEngine;

[CreateAssetMenu(fileName = "DotLinkConfig", menuName = "Hello, How Are You?/PC/Puzzles/DotLinkConfig")]
public class DotLinkConfig : ScriptableObject
{
    public Vector2Int gridSize;
    public DotConfig[] dotConfigs;
}

[Serializable]
public struct DotConfig
{
    public Color color;
    public Vector2Int posA;
    public Vector2Int posB;
}