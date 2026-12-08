using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LaserGrid:MonoBehaviour
{
    [SerializeField] Transform gridParent;
    [SerializeField] GameObject gridCellPrefab;
    private Dictionary<Vector2Int, RectTransform> gridLookup = new();
    private Dictionary<Vector2Int, LaserGridEntity> gridObjects = new();
    private Vector2Int gridSize;

    public bool TryGetEntity(Vector2Int cell, out LaserGridEntity entity)
    => gridObjects.TryGetValue(cell, out entity);
    public void InitializeGrid(Vector2Int gridSize)
    {
        this.gridSize = gridSize;
        gridLookup = new();
        GridLayoutGroup g = gridParent.GetOrAddComponent<GridLayoutGroup>();
        g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        g.constraintCount = gridSize.x;
        g.startCorner = GridLayoutGroup.Corner.LowerLeft;
        for(int i = 0; i < gridSize.x * gridSize.y; i++)
        {
            RectTransform rect = Instantiate(gridCellPrefab, gridParent).GetComponent<RectTransform>();
            var pos = new Vector2Int(i % gridSize.x, i / gridSize.x);
            gridLookup.Add(pos, rect);
        }
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)gridParent);
    }   

    public RectTransform GetRectAtCell(Vector2Int cell)
    {
        return gridLookup[cell];
    }

    public bool AddToGrid(Vector2Int cell, LaserGridEntity entity)
    {
        if(!gridObjects.TryAdd(cell, entity))
        {
            return false;
        }
        entity.cell = cell;
        return true;
    }

    public bool InGrid(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < gridSize.x
            && pos.y >= 0 && pos.y < gridSize.y;
    }
}
