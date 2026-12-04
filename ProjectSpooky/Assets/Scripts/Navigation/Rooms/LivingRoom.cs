using UnityEngine;

public class LivingRoom:Room
{
    protected override void OnEnter()
    {
        Debug.Log("Entered living room");

    }

    protected override void OnExit()
    {
        Debug.Log("Exited living room");
    }
}
