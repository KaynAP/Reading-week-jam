using UnityEngine;

[CreateAssetMenu(fileName = "WebsiteSO", menuName = "Hello, How Are You?/PC/Web Browser/WebsiteSO")]
public class WebsiteSO : ScriptableObject
{
    public string url;
    public string title;
    public GameObject webpagePrefab;
}
