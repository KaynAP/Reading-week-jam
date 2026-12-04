using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class Room:MonoBehaviour
{
    public GameObject roomVisuals;
    public List<TransitionButton> transitionButtons = new List<TransitionButton>();
    public void EnterRoom()
    {
        SetRoomAttributes(true);
        foreach(TransitionButton tb in transitionButtons)
        {
            tb.button.onClick.AddListener(() => NavigationController.Instance.ChangeRooms(tb.targetRoom));
        }
        OnEnter();
    }

    public void ExitRoom()
    {
        foreach (TransitionButton tb in transitionButtons)
        {
            tb.button.onClick.RemoveListener(() => NavigationController.Instance.ChangeRooms(tb.targetRoom));
        }
        SetRoomAttributes(false);
        OnExit();
    }

    private void SetRoomAttributes(bool val_)
    {
        roomVisuals.SetActive(val_);
        foreach (TransitionButton b in transitionButtons)
        {
            b.button.enabled = val_;
        }
    }

    protected abstract void OnEnter();
    protected abstract void OnExit();
}
