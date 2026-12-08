using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class LaserRenderer:MonoBehaviour
{
    [SerializeField] private RectTransform container;
    [SerializeField] private Image segmentPrefab;
    [SerializeField] private float thickness;

    private readonly List<Image> pool = new List<Image>();
    private int used;

    public void BeginFrame() => used = 0;

    public void EndFrame()
    {
        for (int i = used; i < pool.Count; i++)
            pool[i].gameObject.SetActive(false);
    }

    public void DrawPath(List<Vector2Int> path, LaserGrid grid)
    {
        if (path.Count < 2) return;
        Vector2 segStart = CellToLocal(grid, path[0]);

        for(int i = 1; i < path.Count; i++)
        {
            bool isLast = i == path.Count - 1;
            bool isTurn = !isLast && (path[i] - path[i - 1]) != (path[i + 1] - path[i]);

            if(isLast || isTurn)
            {
                Vector2 segEnd = CellToLocal(grid, path[i]);
                DrawSegment(segStart, segEnd);
                segStart = segEnd;
            }
        }
    }

    private Vector2 CellToLocal(LaserGrid grid, Vector2Int cell)
    {
        RectTransform rect = grid.GetRectAtCell(cell);
        Vector3 world = rect.TransformPoint(rect.rect.center);
        return container.InverseTransformPoint(world);
    }

    private void DrawSegment(Vector2 a, Vector2 b)
    {
        Image img = GetSegment();
        RectTransform rt = img.rectTransform;

        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.localPosition = (a + b) * 0.5f;

        Vector2 delta = b - a;
        float length = delta.magnitude + thickness;     
        bool horizontal = Mathf.Abs(delta.x) > Mathf.Abs(delta.y);
        rt.sizeDelta = horizontal ? new Vector2(length, thickness)
                                  : new Vector2(thickness, length);
    }

    private Image GetSegment()
    {
        if (used >= pool.Count)
            pool.Add(Instantiate(segmentPrefab, container));

        Image img = pool[used++];
        img.gameObject.SetActive(true);
        return img;
    }
}
