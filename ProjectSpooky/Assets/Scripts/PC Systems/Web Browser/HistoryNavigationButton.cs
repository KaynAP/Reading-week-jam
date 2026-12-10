using UnityEngine;
using UnityEngine.UI;

public class HistoryNavigationButton:MonoBehaviour
{
    private bool currentState;
    [SerializeField] private Image img;
    [SerializeField] private Sprite active;
    [SerializeField] private Sprite inactive;
    [SerializeField] Button button;

    public void UpdateState(bool newState)
    {
        currentState = newState;
        button.interactable = currentState;
        if (currentState)
        {
            img.sprite = active;
            return;
        }
        img.sprite = inactive;
    }


}
