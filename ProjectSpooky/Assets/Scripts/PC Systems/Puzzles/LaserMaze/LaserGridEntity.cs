using UnityEngine;

public class LaserGridEntity:MonoBehaviour
{
    public Vector2Int cell;

    public void SetPosition(Vector2Int cell_) => cell = cell_;
}
