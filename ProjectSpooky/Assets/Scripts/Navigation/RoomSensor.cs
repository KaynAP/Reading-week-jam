using System;
using UnityEngine;

[Serializable]
public class RoomSensor
{
    public int sensorID;
    public bool sensorEnabled;
    public event Action<int, bool> OnSensorChanged;
    public void DisableSensor()
    {
        sensorEnabled = false;
        OnSensorChanged?.Invoke(sensorID, sensorEnabled);
    }

    public void EnableSensor()
    {
        sensorEnabled = true;
        OnSensorChanged?.Invoke(sensorID, sensorEnabled);
    }
}
