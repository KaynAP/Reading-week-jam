using System.Collections.Generic;
using UnityEngine;

public class LaserSpawner:LaserGridEntity
{
 

    [SerializeField] public LaserDirection direction;
}
public enum LaserDirection { Up, Down, Left, Right }


public static class LaserDirectionExtensions
{
    public static Vector2Int ToVector(this LaserDirection dir)
    {
        switch (dir)
        {
            case LaserDirection.Up: return Vector2Int.up;
            case LaserDirection.Down: return Vector2Int.down;
            case LaserDirection.Left: return Vector2Int.left;
            case LaserDirection.Right: return Vector2Int.right;
            default: return Vector2Int.zero;
        }
    }
}
