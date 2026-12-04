using UnityEngine;

public class Bathroom : Room
{
    protected override void OnEnter()
    {
        Debug.Log("Entered bathroom");
    }

    protected override void OnExit()
    {
        Debug.Log("Exited bathroom");
    }
}
