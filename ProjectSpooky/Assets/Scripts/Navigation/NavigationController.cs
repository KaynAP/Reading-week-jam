using UnityEngine;

public class NavigationController : MonoBehaviour
{
    private Room currentRoom;
    public Room startingRoom;
    public static NavigationController Instance;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        currentRoom = startingRoom;
        startingRoom.EnterRoom();

    }

    public void ChangeRooms(Room targetRoom)
    {
        currentRoom.ExitRoom();
        currentRoom = targetRoom;
        currentRoom.EnterRoom();
    }
}
