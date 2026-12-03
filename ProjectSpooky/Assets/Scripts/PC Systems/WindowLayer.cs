using UnityEngine;

public enum WindowLayer
{
    Menu = 0,   // Navigation history: pause, inventory, submenus. Cancel goes back.
    Modal = 1,  // Interruptions: dialog, confirmations, pickers. Don't affect menu history or game state.
}
