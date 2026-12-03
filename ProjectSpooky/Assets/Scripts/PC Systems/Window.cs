using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEditor.Experimental.GraphView.GraphView;

public abstract class Window:MonoBehaviour
{
    private CanvasGroup canvasGroup;
    public bool IsOpen { get; private set; }
    public bool IsFocused { get; private set; }
    public virtual WindowLayer Layer => WindowLayer.Menu;

    protected CanvasGroup Group
    {
        get
        {
            // Covers menus that had the script attached before RequireComponent was added.
            if (canvasGroup == null && !TryGetComponent(out canvasGroup))
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            return canvasGroup;
        }
    }
    public void Open()
    {
        gameObject.SetActive(true);
        IsOpen = true;
        Group.interactable = false;

        OnOpen();
        
    }

    public void Close()
    {
        if (IsOpen == false) return;
        IsOpen = false;
        IsFocused = false;
        Group.interactable = false;
        OnClose();
        gameObject.SetActive(false);
    }

    public void Focus()
    {
        if (IsOpen) ApplyFocus();
    }

    public void Unfocus()
    {
        if (!IsFocused) return;
        Group.interactable = false;
        IsFocused = false;
        OnUnfocus();
    }
    private void ApplyFocus()
    {
        if (IsFocused) return;

        Group.interactable = true;
        IsFocused = true;
        OnFocus();

    }
    public abstract void OnOpen();
    public abstract void OnClose();

    public abstract void OnFocus();
    public abstract void OnUnfocus();
}
