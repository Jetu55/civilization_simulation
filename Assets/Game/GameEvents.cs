using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEvents
{
    public event Action<float> SunUpdateIntervalChanged;
    public void InvokeSunUpdateIntervalChanged(float time) => SunUpdateIntervalChanged?.Invoke(time);

    public event Action<bool> DayNightChanged;
    public void InvokeDayNightChanged(bool isDay) => DayNightChanged?.Invoke(isDay);

    public event Action<CameraPosition> CameraHeightChanged;
    public void InvokeCameraPositionChanged(CameraPosition camPos) => CameraHeightChanged?.Invoke(camPos);

    public event Action<ITerritory, Color, byte> TerritoryChanged;
    public void InvokeTerritoryChanged(ITerritory territory, Color color, byte civId) => TerritoryChanged?.Invoke(territory, color, civId);
}
