using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class ContentResizer : MonoBehaviour
{
    [SerializeField] private float bottomPadding = 20f;
    [SerializeField] private RectTransform content;
    [SerializeField] private VoidEventChannelSO siteLoadedEvent;
    private void Awake()
    {
        siteLoadedEvent.OnEventRaised += Resize;
    }
    public void Resize()
    {
        Debug.Log("resize");
        Canvas.ForceUpdateCanvases();

        float lowestPoint = 0f;

        foreach (RectTransform child in content)
        {
            if (!child.gameObject.activeSelf) continue;

            // Child bounds in content's local space
            Bounds b = RectTransformUtility.CalculateRelativeRectTransformBounds(content, child);

            // Distance from the top edge of content down to the child's bottom edge
            float bottomFromTop = content.rect.yMax - b.min.y;

            if (bottomFromTop > lowestPoint)
                lowestPoint = bottomFromTop;
        }

        content.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical,
            lowestPoint + bottomPadding);
    }
}