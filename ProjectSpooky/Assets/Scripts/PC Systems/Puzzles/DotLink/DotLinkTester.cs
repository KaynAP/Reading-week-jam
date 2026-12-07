using UnityEngine;

public class DotLinkTester:MonoBehaviour
{
    public DotLinkConfig config;
    public DotLinkManager player;

    [ContextMenu("Init")]
    public void Init()
    {
        player.StartPuzzle(config);
    }
}
