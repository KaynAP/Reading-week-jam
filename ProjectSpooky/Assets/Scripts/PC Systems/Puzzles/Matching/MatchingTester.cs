using UnityEngine;

public class MatchingTester : MonoBehaviour
{
    public MatchGameManager manager;
    public MatchingDeckSO deck;

    private void Start()
    {
        manager.InitializeMatchingGame(deck);
    }
}
