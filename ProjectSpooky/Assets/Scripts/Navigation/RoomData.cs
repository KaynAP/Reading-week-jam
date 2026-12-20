using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RoomData
{
    public List<RoomSensor> sensors = new List<RoomSensor>();
    public event Action<List<RoomSensor>> OnRoomUpdated;
    public void InitializeRoomData()
    {
        foreach (var sensor in sensors)
        {
            sensor.OnSensorChanged += (i, b) => OnRoomUpdated?.Invoke(sensors);
        }
    }

    public void DeinitializeRoomData()
    {
        foreach (var sensor in sensors)
        {
            sensor.OnSensorChanged -= (i, b) => OnRoomUpdated?.Invoke(sensors);
        }
    }
}
