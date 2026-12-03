using UnityEngine;
using UnityEngine.UI;

public class DesktopWindow : Window
{
    [Header("Desktop Icons")]
    [SerializeField] private Button recycleBinIcon;
    [SerializeField] private Button homeSecurityIcon;
    [SerializeField] private Button webBrowserIcon;
    [SerializeField] private Button emailIcon;
    [SerializeField] private Button notepadIcon;
    [SerializeField] private Button myComputerIcon;
    public override void OnClose()
    {
    }

    public override void OnFocus()
    {
        recycleBinIcon.onClick.AddListener(() => WindowController.Instance.Open<RecycleBinWindow>());
        homeSecurityIcon.onClick.AddListener(() => WindowController.Instance.Open<HomeSecurityLoginWindow>());
        webBrowserIcon.onClick.AddListener(() => WindowController.Instance.Open<WebBrowserWindow>());
        emailIcon.onClick.AddListener(() => WindowController.Instance.Open<EmailWindow>());
        notepadIcon.onClick.AddListener(() => WindowController.Instance.Open<NotepadWindow>());
        myComputerIcon.onClick.AddListener(() => WindowController.Instance.Open<MyComputerWindow>());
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
