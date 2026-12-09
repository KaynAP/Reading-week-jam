using UnityEngine;

public class DotLinkTester:MonoBehaviour
{
    public DotLinkConfig config;
    public DotLinkManager player;

    public void Start()
    {
        player.StartPuzzle(config);
    }
}
