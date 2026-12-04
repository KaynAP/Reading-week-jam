using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WebsiteDatabaseSO", menuName = "Hello, How Are You?/PC/Web Browser/WebsiteDatabaseSO")]
public class WebsiteDatabaseSO : ScriptableObject
{
    public List<WebsiteSO> websites;

    public Dictionary<string, GameObject> GetWebpageDictionary()
    {
        Dictionary<string, GameObject> webpageDict = new Dictionary<string, GameObject>();

        foreach(var webpage in websites)
        {
            webpageDict.Add(webpage.url, webpage.webpagePrefab);
        }

        return webpageDict;
    }
}
