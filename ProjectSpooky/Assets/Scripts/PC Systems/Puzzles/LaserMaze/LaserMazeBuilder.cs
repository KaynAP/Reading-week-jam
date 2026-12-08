using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class LaserMazeBuilder
{
    public Vector2Int gridSize = new Vector2Int(8, 6);
    public List<LaserSpawnData> spawnerData = new();
    public List<MirrorSpawnData> mirrorData = new();
    public List<Vector2Int> goalLocations = new();
    public List<Vector2Int> obstacleLocations = new();
    public static int AngleCount => LaserMazeMirror.Angles.Length;


    public bool InBounds(Vector2Int c) =>
        c.x >= 0 && c.x < gridSize.x && c.y >= 0 && c.y < gridSize.y;

    public int SpawnerIndexAt(Vector2Int cell) => spawnerData.FindIndex(s => s.cell == cell);
    public int MirrorIndexAt(Vector2Int cell) => mirrorData.FindIndex(m => m.cell == cell);
    public bool HasGoalAt(Vector2Int cell) => goalLocations.Contains(cell);

    public bool HasObstacleAt(Vector2Int cell) => obstacleLocations.Contains(cell);

    public bool IsEmpty(Vector2Int cell) =>
        SpawnerIndexAt(cell) < 0 && MirrorIndexAt(cell) < 0 && !HasGoalAt(cell);


    public void SetGridSize(Vector2Int size)
    {
        gridSize = new Vector2Int(Mathf.Max(1, size.x), Mathf.Max(1, size.y));
        spawnerData.RemoveAll(s => !InBounds(s.cell));
        mirrorData.RemoveAll(m => !InBounds(m.cell));
        goalLocations.RemoveAll(g => !InBounds(g));
    }

    public bool AddSpawner(Vector2Int cell, LaserDirection startingDirection)
    {
        if (!InBounds(cell) || !IsEmpty(cell)) return false;
        spawnerData.Add(new LaserSpawnData { cell = cell, startingDirection = startingDirection });
        return true;
    }

    public bool AddMirror(Vector2Int cell, int angleIndex = 0)
    {
        if (!InBounds(cell) || !IsEmpty(cell)) return false;
        mirrorData.Add(new MirrorSpawnData { cell = cell, direction = Mathf.Abs(angleIndex) % AngleCount });
        return true;
    }

    public bool AddObstacle(Vector2Int cell)
    {
        if (!InBounds(cell) || !IsEmpty(cell)) return false;
        obstacleLocations.Add(cell);
        return true;
    }
    public bool AddGoal(Vector2Int cell)
    {
        if (!InBounds(cell) || !IsEmpty(cell)) return false;
        goalLocations.Add(cell);
        return true;
    }


    public void RotateSpawner(int index)
    {
        if (index < 0 || index >= spawnerData.Count) return;
        LaserSpawnData data = spawnerData[index];
        data.startingDirection = Clockwise(data.startingDirection);
        spawnerData[index] = data;
    }

    public void RotateMirror(int index)
    {
        if (index < 0 || index >= mirrorData.Count) return;
        MirrorSpawnData data = mirrorData[index];
        data.direction = (data.direction + 1) % AngleCount;
        mirrorData[index] = data;
    }

    public static LaserDirection Clockwise(LaserDirection d)
    {
        switch (d)
        {
            case LaserDirection.Up: return LaserDirection.Right;
            case LaserDirection.Right: return LaserDirection.Down;
            case LaserDirection.Down: return LaserDirection.Left;
            default: return LaserDirection.Up;
        }
    }

    public void RemoveAt(Vector2Int cell)
    {
        spawnerData.RemoveAll(s => s.cell == cell);
        mirrorData.RemoveAll(m => m.cell == cell);
        goalLocations.Remove(cell);
        obstacleLocations.Remove(cell);
    }

    public void Clear()
    {
        spawnerData.Clear();
        mirrorData.Clear();
        goalLocations.Clear();
        obstacleLocations.Clear();
    }


    public void LoadFrom(LaserMazeConfig config)
    {
        gridSize = new Vector2Int(Mathf.Max(1, config.gridSize.x), Mathf.Max(1, config.gridSize.y));
        spawnerData = new List<LaserSpawnData>(config.laserSpawns ?? new LaserSpawnData[0]);
        mirrorData = new List<MirrorSpawnData>(config.mirrorSpawns ?? new MirrorSpawnData[0]);
        goalLocations = new List<Vector2Int>(config.goalSpawns ?? new Vector2Int[0]);
        obstacleLocations = new List<Vector2Int>(config.obstacleSpawns ?? new Vector2Int[0]);
    }

    public void ApplyTo(LaserMazeConfig config)
    {
        config.gridSize = gridSize;
        config.laserSpawns = spawnerData.ToArray();
        config.mirrorSpawns = mirrorData.ToArray();
        config.goalSpawns = goalLocations.ToArray();
        config.obstacleSpawns = obstacleLocations.ToArray();
    }
}