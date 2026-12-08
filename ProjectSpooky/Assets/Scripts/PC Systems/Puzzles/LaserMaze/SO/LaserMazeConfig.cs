using System;
using UnityEngine;

[CreateAssetMenu(fileName = "LaserMazeConfig", menuName = "Hello, How Are You?/PC/Puzzles/LaserMazeConfig")]
public class LaserMazeConfig : ScriptableObject
{
    public Vector2Int gridSize;
    public LaserSpawnData[] laserSpawns;
    public MirrorSpawnData[] mirrorSpawns;
    public Vector2Int[] goalSpawns;
    public Vector2Int[] obstacleSpawns;
}

[Serializable]
public struct LaserSpawnData
{
    public Vector2Int cell;
    public LaserDirection startingDirection;
}

[Serializable]
public struct MirrorSpawnData
{
    public Vector2Int cell;
    public int direction;
}



