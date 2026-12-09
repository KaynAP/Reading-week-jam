using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;
using UnityEngine.UI;

public class MatchGameManager : MonoBehaviour
{
    [SerializeField] private Transform cardParent;
    [SerializeField] private Transform referenceParent;
    [SerializeField] private GameObject referencePrefab;
    [SerializeField] private MatchCard cardPrefab;
    private List<RectTransform> references = new List<RectTransform>();
    private const float CELL_SIZE_X = 238.5f;
    private const float CELL_SIZE_Y = 400f;
    private MatchCard cardA;
    private MatchCard cardB;
    private HashSet<MatchCard> cardsInPlay = new();

    public event Action OnWin;
    private bool animating = false;
    public void InitializeMatchingGame(MatchingDeckSO config)
    {
        GridLayoutGroup g = referenceParent.GetOrAddComponent<GridLayoutGroup>();
        g.constraint = GridLayoutGroup.Constraint.FixedRowCount;
        g.cellSize = new Vector2(CELL_SIZE_X, CELL_SIZE_Y);
        g.constraintCount = 2;
        g.spacing = new Vector2(10, 10);
        g.startCorner = GridLayoutGroup.Corner.UpperLeft;
        MatchingCardData[] deck = MatchController.ShuffleDeck(config);
        foreach (MatchingCardData card in deck)
        {
            GameObject obj = Instantiate(referencePrefab, referenceParent);
            references.Add(obj.GetComponent<RectTransform>());
        }

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)referenceParent);
        for (int i = 0; i < deck.Length; i++)
        {
            MatchCard c = Instantiate(cardPrefab, cardParent);
            c.InitializeCard(deck[i]);
            c.OnCardClicked += FlipCard;
            cardsInPlay.Add(c);
            c.GetComponent<RectTransform>().position = references[i].position;
        }
    }

    private void FlipCard(MatchCard card)
    {
        if (animating || card == cardA || card == cardB) return;

        // play flipping animation here
        card.FlipCard();
        if(cardA == null)
        {
            cardA = card;
            return;
        }

        cardB = card;
        StartCoroutine(CheckMatch());
    }

    private IEnumerator CheckMatch()
    {
        animating = true;
        bool result = MatchController.CheckMatch(cardA.data.id, cardB.data.id);
        yield return new WaitForSeconds(0.5f);
        if (result)
        {
            // play remove animation here

            Destroy(cardA.gameObject);
            Destroy(cardB.gameObject);
            cardsInPlay.Remove(cardA);
            cardsInPlay.Remove(cardB);

        }
        else
        {
            cardA.FlipCard();
            cardB.FlipCard();
   
        }
        cardA = null;
        cardB = null;
        animating = false;
        if(cardsInPlay.Count == 0)
        {
            OnWin?.Invoke();
        }
        // play flip back over animation here

    }
}
