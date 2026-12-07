using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DotLinkCell:MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler {

    public Vector2Int position;
    private Dot dot;
    public bool occupied;
    public void SetPosition(Vector2Int _position) => position = _position;
    public void SetDot(Dot _dot) => dot = _dot;
    public Dot GetDot()=> dot;

    public event Action<DotLinkCell> OnClick;
    public event Action<DotLinkCell> OnRelease;

    public event Action<DotLinkCell> OnCellEnter;
    public event Action<DotLinkCell> OnCellExit;
    public void OnPointerDown(PointerEventData eventData)
    {
        OnClick?.Invoke(this);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        OnRelease?.Invoke(this);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        OnCellEnter?.Invoke(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        OnCellExit?.Invoke(this);
    }
}
