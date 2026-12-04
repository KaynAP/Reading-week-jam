using UnityEngine;

public class WebNavigationButton:MonoBehaviour
{
    [SerializeField] private WebsiteSO targetWebsite;

    public void GoToWebsite()
    {
        WebBrowserManager.Instance.TryLoadURL(targetWebsite.url);
    }
}
