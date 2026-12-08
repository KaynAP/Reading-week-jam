using System;
using UnityEngine;

[CreateAssetMenu(fileName = "LaserMazeConfig", menuName = "Hello, How Are You?/PC/Puzzles/LaserMazeConfig")]
public class LaserMazeConfig : ScriptableObject
{
    public Vector2Int gridSize;
    public LaserSpawnData[] laserSpawns;
    public Vector2Int[] mirrorSpawns;
}

[Serializable]
public struct LaserSpawnData
{
    public Vector2Int cell;
    public LaserDirection startingDirection;
}


