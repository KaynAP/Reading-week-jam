using UnityEngine;

public class LaserMazeTester:MonoBehaviour
{
    public LaserMazeConfig config;
    public LaserMazeManager manager;

    public void Start()
    {
        manager.InitializeMaze(config);
    }
}
