using UnityEngine;

public class Hallway:Room
{
    protected override void OnEnter()
    {
        Debug.Log("Entered hallway");

    }

    protected override void OnExit()
    {
        Debug.Log("Exited hallway");
    }
}
