using UnityEngine;

public class LaserMazeTester:MonoBehaviour
{
    public LaserMazeConfig config;
    public LaserMazeManager manager;

    [ContextMenu("Test")]
    public void Test()
    {
        manager.InitializeMaze(config);
    }
}
