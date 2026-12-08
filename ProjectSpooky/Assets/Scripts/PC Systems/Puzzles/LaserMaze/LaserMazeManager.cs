using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;

public class LaserMazeManager:MonoBehaviour
{
    [SerializeField] private LaserGrid laserGrid;
    [SerializeField] private List<LaserSpawner> laserSpawners;
    [SerializeField] private LaserRenderer laserRenderer;
    private Dictionary<LaserSpawner, List<Vector2Int>> laserPaths = new();

    public void InitializeMaze(LaserMazeConfig config)
    {
        laserGrid.InitializeGrid(config.gridSize);
        foreach(var spawnerData in config.laserSpawns)
        {
            var go = new GameObject();
            
            LaserSpawner spawner = go.AddComponent<LaserSpawner>();
            laserGrid.AddToGrid(spawnerData.cell, spawner);
            laserSpawners.Add(spawner);
        }

        foreach(var mirrorData in config.mirrorSpawns)
        {
            var go = new GameObject();
            LaserMazeMirror mirror = go.AddComponent<LaserMazeMirror>();
            laserGrid.AddToGrid(mirrorData, mirror);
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
                else
                    break;                         
            }
        }

    }

    private void RedrawLasers()
    {
        laserRenderer.BeginFrame();
        foreach (var spawner in laserPaths.Keys)
        {
            UpdateLaser(spawner);
            laserRenderer.DrawPath(laserPaths[spawner], laserGrid);
        }
        laserRenderer.EndFrame();
    }
}
