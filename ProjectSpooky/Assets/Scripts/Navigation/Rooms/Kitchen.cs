using UnityEngine;

public class Kitchen:Room
{
    protected override void OnEnter()
    {
        Debug.Log("Entered kitchen");

    }

    protected override void OnExit()
    {
        Debug.Log("Exited kitchen");
    }
}
