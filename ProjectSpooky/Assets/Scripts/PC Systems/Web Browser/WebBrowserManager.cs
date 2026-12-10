using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WebBrowserManager:MonoBehaviour
{
    [SerializeField] private WebsiteDatabaseSO websiteDB;
    [SerializeField] private Transform websiteParent;
    [SerializeField] private ContentResizer contentResizer;
    private GameObject currentWebsite;
    private Dictionary<string, GameObject> websites = new();
    public static WebBrowserManager Instance;
    private WebHistory webHistory;

    [Header("Visuals")]
    [SerializeField] private TMP_InputField urlInput;
    [SerializeField] private TMP_Text windowName;
    [SerializeField] private TMP_Text tabName;

    [Header("Buttons")]
    [SerializeField] private HistoryNavigationButton forwardButton;
    [SerializeField] private HistoryNavigationButton backButton;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        websites = websiteDB.GetWebpageDictionary();
        webHistory = new WebHistory();
        webHistory.OnHistoryChanged += UpdateHistoryButtonStates;
    }

    private void UpdateHistoryButtonStates(int index)
    {
        int count = webHistory.GetHistory().Count;

        forwardButton.UpdateState(index < count - 1);
        backButton.UpdateState(index > 0);
    }

    public void TryLoadURL(string url, bool historyNav = false)
    {
        Debug.Log("trying url " + url);
        if(websites.TryGetValue(url, out var website))
        {
            Debug.Log("found website");
            urlInput.text = url;
            // instantiate webpage
            if (currentWebsite != null) Destroy(currentWebsite);
            currentWebsite = Instantiate(website, websiteParent);
            contentResizer.Resize();
            if (historyNav == false) webHistory.AddToHistory(url);
            return;
        }

        // show 404 page

    }

    public void ForwardPressed()
    {
        TryLoadURL(webHistory.MoveForward(), true);
    }

    public void BackPressed()
    {
        TryLoadURL(webHistory.MoveBack(), true);
    }

}
