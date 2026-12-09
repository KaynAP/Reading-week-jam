using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public static class MatchController
{
    public static bool CheckMatch(int a, int b) => a == b;

    public static MatchingCardData[] ShuffleDeck(MatchingDeckSO config)
    {
        MatchingCardData[] source = config.cards;
        MatchingCardData[] cards = new MatchingCardData[source.Length * 2];

        for (int i = 0; i < source.Length; i++)
        {
            cards[i * 2] = source[i];
            cards[i * 2 + 1] = source[i];
        }

        for (int i = 0; i < cards.Length; i++)
        {
            MatchingCardData tmp = cards[i];
            int r = Random.Range(i, cards.Length);
            cards[i] = cards[r];
            cards[r] = tmp;
        }

        return cards;
    }
}
