using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class WebBrowserWindow : Window
{
    [SerializeField] private InputAction submitURL;
    [SerializeField] private TMP_InputField urlInputField;
    public override void OnClose()
    {
    }

    public override void OnFocus()
    {
        submitURL.Enable();
        submitURL.performed += ctx => WebBrowserManager.Instance.TryLoadURL(urlInputField.text);
    }

    public override void OnOpen()
    {
    }

    public override void OnUnfocus()
    {
        submitURL.Disable();
        submitURL.performed -= ctx => WebBrowserManager.Instance.TryLoadURL(urlInputField.text);
    }
}
