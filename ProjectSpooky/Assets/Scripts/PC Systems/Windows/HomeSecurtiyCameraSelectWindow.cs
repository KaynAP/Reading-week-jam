using UnityEngine;
using UnityEngine.UI;

public class HomeSecurtiyCameraSelectWindow : Window
{
    [SerializeField] private Button livingRoomButton;
    [SerializeField] private Button kitchenButton;
    [SerializeField] private Button hallwayButton;
    [SerializeField] private Button bathroomButton;
    [SerializeField] private Button laundryButton;
    public override void OnClose()
    {
    }

    public override void OnFocus()
    {
        // tie buttons to appropriate cam screen
        livingRoomButton.onClick.AddListener(() =>
            WindowController.Instance.Open<HomeSecurityCameraViewWindow>(
                window => window.LoadCamera(SecurityCamRoom.LIVING_ROOM)));

        kitchenButton.onClick.AddListener(() =>
           WindowController.Instance.Open<HomeSecurityCameraViewWindow>(
               window => window.LoadCamera(SecurityCamRoom.KITCHEN)));

        hallwayButton.onClick.AddListener(() =>
           WindowController.Instance.Open<HomeSecurityCameraViewWindow>(
               window => window.LoadCamera(SecurityCamRoom.HALLWAY)));

        bathroomButton.onClick.AddListener(() =>
           WindowController.Instance.Open<HomeSecurityCameraViewWindow>(
               window => window.LoadCamera(SecurityCamRoom.BATHROOM)));

        laundryButton.onClick.AddListener(() =>
           WindowController.Instance.Open<HomeSecurityCameraViewWindow>(
               window => window.LoadCamera(SecurityCamRoom.LAUNDRY)));
    }

    public override void OnOpen()
    {
    }

    public override void OnUnfocus()
    {
        livingRoomButton.onClick.RemoveAllListeners();
        kitchenButton.onClick.RemoveAllListeners();
        hallwayButton.onClick.RemoveAllListeners();
        bathroomButton.onClick.RemoveAllListeners();
        laundryButton.onClick.RemoveAllListeners();
    }
}
