using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;

public class LaserMazeManager:MonoBehaviour
{
    [SerializeField] private LaserGrid laserGrid;
    [SerializeField] private List<LaserSpawner> laserSpawners;
    [SerializeField] private LaserRenderer laserRenderer;
    private Dictionary<LaserSpawner, List<Vector2Int>> laserPaths = new();

    [Header("Instantiation")]
    [SerializeField] private GameObject laserSpawnerPrefab;
    [SerializeField] private GameObject mirrorPrefab;
    [SerializeField] private GameObject goalPrefab;
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] Transform entityParent;
    private List<LaserMazeGoal> goals = new();
    public void InitializeMaze(LaserMazeConfig config)
    {   
        laserSpawners.Clear();
        goals.Clear();
        laserPaths.Clear();
        laserGrid.InitializeGrid(config.gridSize);
     
        foreach(var spawnerData in config.laserSpawns)
        {
            LaserSpawner spawner = Instantiate(laserSpawnerPrefab, entityParent).GetComponent<LaserSpawner>();
            laserGrid.AddToGrid(spawnerData.cell, spawner);
            spawner.GetComponent<RectTransform>().position = laserGrid.GetRectAtCell(spawnerData.cell).position;
            laserSpawners.Add(spawner);
        }

        foreach(var mirrorData in config.mirrorSpawns)
        {
            LaserMazeMirror mirror = Instantiate(mirrorPrefab, entityParent).GetComponent<LaserMazeMirror>();
            laserGrid.AddToGrid(mirrorData.cell, mirror);
            mirror.GetComponent<RectTransform>().position = laserGrid.GetRectAtCell(mirrorData.cell).position;
            mirror.OnRotate += (m) => FireLasers();
        }

        foreach(var goalData in config.goalSpawns)
        {
            LaserMazeGoal goal = Instantiate(goalPrefab, entityParent).GetComponent<LaserMazeGoal>();
            laserGrid.AddToGrid(goalData, goal);
            goals.Add(goal);
            goal.GetComponent<RectTransform>().position = laserGrid.GetRectAtCell(goalData).position;

        }

        foreach(var obstacleData in config.obstacleSpawns)
        {
            LaserMazeObstacle obstacle = Instantiate(obstaclePrefab,entityParent).GetComponent<LaserMazeObstacle>();
            laserGrid.AddToGrid(obstacleData, obstacle);
            obstacle.GetComponent<RectTransform>().position = laserGrid.GetRectAtCell(obstacleData).position;
        }
        FireLasers();
    }
    public void FireLasers()
    {
        foreach (var laser in laserSpawners)
            laserPaths[laser] = new List<Vector2Int>();   
        RedrawLasers();
    }

    private void UpdateLaser(LaserSpawner spawner)
    {
        List<Vector2Int> path = laserPaths[spawner];
        path.Clear();

        Vector2Int pos = spawner.cell;            
        Vector2Int dir = spawner.direction.ToVector();
        path.Add(pos);

        const int maxSteps = 500;
        for (int i = 0; i < maxSteps; i++)
        {
            pos += dir;
            if (!laserGrid.InGrid(pos)) break;     
            path.Add(pos);

            if (laserGrid.TryGetEntity(pos, out var entity))
            {
                if (entity is LaserMazeMirror mirror)
                    dir = mirror.Reflect(dir);
                else if (entity is LaserMazeGoal goal)
                {
                    goal.activated = true;
                    break;
                }
                else
                    break;                         
            }
        }

    }

    private void RedrawLasers()
    {
        foreach (var goal in goals) goal.activated = false;

        laserRenderer.BeginFrame();
        foreach (var spawner in laserPaths.Keys)
        {
            UpdateLaser(spawner);
            laserRenderer.DrawPath(laserPaths[spawner], laserGrid);
        }
        laserRenderer.EndFrame();

        // check win here
    }
}
