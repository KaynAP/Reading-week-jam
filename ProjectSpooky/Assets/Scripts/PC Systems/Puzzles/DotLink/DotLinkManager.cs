using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class DotLinkManager : MonoBehaviour
{
    [SerializeField] DotLinkGrid grid;
    [SerializeField] RectTransform lineParent;

    [SerializeField] float lineThickness = 24f;
    [SerializeField] bool requireFullGrid = true;

    public event Action PuzzleSolved;

    private class LinkPath
    {
        public Color color;
        public List<DotLinkCell> cells = new List<DotLinkCell>();
        public List<Image> segments = new List<Image>();  
        public bool complete;
        public DotLinkCell Head => cells[cells.Count - 1];
    }

    private readonly Dictionary<Color, LinkPath> paths = new Dictionary<Color, LinkPath>();
    private readonly Dictionary<DotLinkCell, LinkPath> owner = new Dictionary<DotLinkCell, LinkPath>();

    private DotLinkConfig config;
    private LinkPath activePath;
    private Dot selectedDot;


    private void OnEnable()
    {
        grid.CellPressed += OnCellPressed;
        grid.CellReleased += OnCellReleased;
        grid.CellEntered += OnCellEntered;
    }

    private void OnDisable()
    {
        grid.CellPressed -= OnCellPressed;
        grid.CellReleased -= OnCellReleased;
        grid.CellEntered -= OnCellEntered;
    }

    public void StartPuzzle(DotLinkConfig newConfig)
    {
        ResetState();
        config = newConfig;
        grid.Build(config);
    }

    private void ResetState()
    {
        foreach (LinkPath p in new List<LinkPath>(paths.Values)) ClearPath(p);
        paths.Clear();
        owner.Clear();
        activePath = null;
        selectedDot = null;
    }


    private void OnCellPressed(DotLinkCell cell)
    {
        Dot dot = cell.GetDot();
        if (dot == null) return;

        selectedDot = dot;

        if (paths.TryGetValue(dot.color, out LinkPath old)) ClearPath(old);

        activePath = new LinkPath { color = dot.color };
        paths[dot.color] = activePath;
        PushCell(activePath, cell);
    }

    private void OnCellReleased(DotLinkCell cell)
    {
        if (activePath != null && !activePath.complete) ClearPath(activePath);

        activePath = null;
        selectedDot = null;

        CheckWin();
    }

    private void OnCellEntered(DotLinkCell cell)
    {
        if (activePath == null) return;

        DotLinkCell head = activePath.Head;
        if (cell == head) return;

        if (activePath.cells.Count >= 2 && cell == activePath.cells[activePath.cells.Count - 2])
        {
            PopLast(activePath);
            return;
        }

        if (activePath.complete) return;
        if (!DotLinkGrid.AreAdjacent(head, cell)) return;
        if (!IsValidMove(cell)) return;

        PushCell(activePath, cell);

        if (cell.GetDot() != null) activePath.complete = true;   
    }


    private bool IsValidMove(DotLinkCell cell)
    {
        if (owner.ContainsKey(cell)) return false;              

        Dot d = cell.GetDot();
        if (d == null) return true;                              

        return d != selectedDot && d.color == selectedDot.color; 
    }

    private void CheckWin()
    {
        if (config == null || paths.Count != config.dotConfigs.Length) return;

        foreach (LinkPath p in paths.Values)
            if (!p.complete) return;

        if (requireFullGrid && owner.Count != grid.CellCount) return;

        PuzzleSolved?.Invoke();
    }


    private void PushCell(LinkPath path, DotLinkCell cell)
    {
        if (path.cells.Count > 0)
            path.segments.Add(CreateSegment(path.Head, cell, path.color));

        path.cells.Add(cell);
        owner[cell] = path;
    }

    private void PopLast(LinkPath path)
    {
        int last = path.cells.Count - 1;

        owner.Remove(path.cells[last]);
        path.cells.RemoveAt(last);

        Destroy(path.segments[last - 1].gameObject);
        path.segments.RemoveAt(last - 1);

        path.complete = false;
    }

    private void ClearPath(LinkPath path)
    {
        foreach (Image seg in path.segments)
            if (seg != null) Destroy(seg.gameObject);

        foreach (DotLinkCell c in path.cells)
            owner.Remove(c);

        path.cells.Clear();
        path.segments.Clear();
        path.complete = false;

        if (paths.TryGetValue(path.color, out LinkPath p) && p == path)
            paths.Remove(path.color);

        if (activePath == path) activePath = null;
    }

    private Image CreateSegment(DotLinkCell a, DotLinkCell b, Color color)
    {
        var go = new GameObject("Segment", typeof(RectTransform), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(lineParent, false);

        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;

        Vector3 pa = lineParent.InverseTransformPoint(a.transform.position);
        Vector3 pb = lineParent.InverseTransformPoint(b.transform.position);
        Vector3 delta = pb - pa;

        bool horizontal = Mathf.Abs(delta.x) > Mathf.Abs(delta.y);
        float length = (horizontal ? Mathf.Abs(delta.x) : Mathf.Abs(delta.y)) + lineThickness;

        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.localPosition = (pa + pb) * 0.5f;
        rt.sizeDelta = horizontal ? new Vector2(length, lineThickness)
                                  : new Vector2(lineThickness, length);
        return img;
    }


}