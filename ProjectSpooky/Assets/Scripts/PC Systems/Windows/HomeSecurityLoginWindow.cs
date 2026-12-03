using UnityEngine;

public class HomeSecurityLoginWindow : Window
{
    public override void OnClose()
    {
    }

    public override void OnFocus()
    {
    }

    public override void OnOpen()
    {
    }

    public override void OnUnfocus()
    {
    }

    public void ValidateLogin()
    {
        // check username and pw for valid login here
        // open camera screen
        WindowController.Instance.Open<HomeSecurtiyCameraSelectWindow>();
    }
}
