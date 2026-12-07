using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DotLinkGrid : MonoBehaviour
{
    [SerializeField] Transform gridParent;
    [SerializeField] DotLinkCell gridCellPrefab;
    [SerializeField] GameObject dotPrefab;
    [SerializeField] Transform dotParent;
    public event Action<DotLinkCell> CellPressed;
    public event Action<DotLinkCell> CellReleased;
    public event Action<DotLinkCell> CellEntered;
    public event Action<DotLinkCell> CellExited;

    private readonly Dictionary<Vector2Int, DotLinkCell> cells = new Dictionary<Vector2Int, DotLinkCell>();

    public Vector2Int Size { get; private set; }
    public int CellCount => cells.Count;
    public IEnumerable<DotLinkCell> Cells => cells.Values;


    public void Build(DotLinkConfig config)
    {
        Clear();

        if (!gridParent.TryGetComponent(out GridLayoutGroup layout))
        {
            Debug.LogError("DotLinkGrid: gridParent needs a GridLayoutGroup.", this);
            return;
        }

        Size = config.gridSize;

        layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        layout.constraintCount = Size.x;

        for (int i = 0; i < Size.x * Size.y; i++)
        {
            var pos = new Vector2Int(i % Size.x, i / Size.x);

            DotLinkCell cell = Instantiate(gridCellPrefab, gridParent);
            cell.gameObject.name = $"X:{pos.x} Y:{pos.y}";
            cell.position = pos;

            cell.OnCellEnter += HandleEnter;
            cell.OnCellExit += HandleExit;
            cell.OnClick += HandlePress;
            cell.OnRelease += HandleRelease;

            cells.Add(pos, cell);
        }

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)gridParent);
        foreach (DotConfig c in config.dotConfigs)
        {
            cells[c.posA].SetDot(new Dot(c.color));
            SpawnDot(c.posA, c.color);
            cells[c.posB].SetDot(new Dot(c.color));
            SpawnDot(c.posB, c.color);

        }
    }

    private void SpawnDot(Vector2Int cell, Color color)
    {
        var go = Instantiate(dotPrefab, dotParent);
        go.GetComponent<Image>().color = color;
        go.GetComponent<RectTransform>().position = cells[cell].GetComponent<RectTransform>().position;
    }

    public void Clear()
    {
        foreach (DotLinkCell cell in cells.Values)
        {
            cell.OnCellEnter -= HandleEnter;
            cell.OnCellExit -= HandleExit;
            cell.OnClick -= HandlePress;
            cell.OnRelease -= HandleRelease;

            cell.transform.SetParent(null);  
            Destroy(cell.gameObject);
        }
        cells.Clear();
        Size = Vector2Int.zero;
    }


    public bool TryGetCell(Vector2Int pos, out DotLinkCell cell) => cells.TryGetValue(pos, out cell);

    public static bool AreAdjacent(DotLinkCell a, DotLinkCell b)
        => Mathf.Abs(a.position.x - b.position.x) + Mathf.Abs(a.position.y - b.position.y) == 1;


    private void HandleEnter(DotLinkCell c) => CellEntered?.Invoke(c);
    private void HandleExit(DotLinkCell c) => CellExited?.Invoke(c);
    private void HandlePress(DotLinkCell c) => CellPressed?.Invoke(c);
    private void HandleRelease(DotLinkCell c) => CellReleased?.Invoke(c);

    private void OnDestroy() => Clear();
}