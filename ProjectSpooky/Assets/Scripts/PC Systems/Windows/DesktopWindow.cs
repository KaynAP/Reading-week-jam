using UnityEngine;
using UnityEngine.UI;

public class DesktopWindow : Window
{
    [Header("Desktop Icons")]
    [SerializeField] private Button recycleBinIcon;
    [SerializeField] private Button homeSecurityIcon;
    public override void OnClose()
    {
    }

    public override void OnFocus()
    {
        recycleBinIcon.onClick.AddListener(() => WindowController.Instance.Open<RecycleBinWindow>());
        homeSecurityIcon.onClick.AddListener(() => WindowController.Instance.Open<HomeSecurityLoginWindow>());
    }

    public override void OnOpen()
    {
    }

    public override void OnUnfocus()
    {
        recycleBinIcon.onClick.RemoveAllListeners();
        homeSecurityIcon.onClick.RemoveAllListeners();
    }
}
