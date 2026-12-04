using UnityEngine;

public class ComputerRoom : Room
{
    protected override void OnEnter()
    {
        Debug.Log("Entered computer room");

    }

    protected override void OnExit()
    {
        Debug.Log("Exited computer room");
    }
}
