using System.Collections.Generic;
using UnityEngine;

public class WebBrowserManager:MonoBehaviour
{
    [SerializeField] private WebsiteDatabaseSO websiteDB;
    [SerializeField] private Transform websiteParent;
    [SerializeField] private ContentResizer contentResizer;
    private GameObject currentWebsite;
    private Dictionary<string, GameObject> websites = new();
    public static WebBrowserManager Instance;
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        websites = websiteDB.GetWebpageDictionary();
    }

    public void TryLoadURL(string url)
    {
        Debug.Log("trying url " + url);
        if(websites.TryGetValue(url, out var website))
        {
            Debug.Log("found website");
            // instantiate webpage
            if (currentWebsite != null) Destroy(currentWebsite);
            currentWebsite = Instantiate(website, websiteParent);
            contentResizer.Resize();
            return;
        }

        // show 404 page

    }

}
