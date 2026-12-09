using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MatchCard : MonoBehaviour, IPointerClickHandler
{
    public event Action<MatchCard> OnCardClicked;
    [SerializeField] private Image cardTexture;
    [SerializeField] private Image backTexture;
    public MatchingCardData data;

    public void InitializeCard(MatchingCardData config)
    {
        cardTexture.sprite = config.card.sprite;
        data = config;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        OnCardClicked?.Invoke(this);
    }

    public void FlipCard()
    {
        backTexture.enabled = !backTexture.enabled;
    }
}
