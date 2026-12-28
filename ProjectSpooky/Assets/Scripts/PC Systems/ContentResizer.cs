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

    private void OnDestroy()
    {
        siteLoadedEvent.OnEventRaised -= Resize;
    }
    public void Resize()
    {
        Debug.Log("resize");
        Canvas.ForceUpdateCanvases();

        float lowestPoint = 0f;

        foreach (RectTransform child in content)
        {
            if (!child.gameObject.activeSelf) continue;

            Bounds b = RectTransformUtility.CalculateRelativeRectTransformBounds(content, child);

            float bottomFromTop = content.rect.yMax - b.min.y;

            if (bottomFromTop > lowestPoint)
                lowestPoint = bottomFromTop;
        }

        content.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical,
            lowestPoint + bottomPadding);
    }
}