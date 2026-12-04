using UnityEngine;

public class LaundryRoom:Room
{
    protected override void OnEnter()
    {
        Debug.Log("Entered laundry room");

    }

    protected override void OnExit()
    {
        Debug.Log("Exited laundry room");
    }
}
