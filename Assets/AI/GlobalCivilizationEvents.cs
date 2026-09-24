using System;

public class GlobalCivilizationEvents
{
    public event Action<Civilization> CivilizationCreated;
    public void InvokeCivilizationCreated(Civilization civ) => CivilizationCreated?.Invoke(civ);


    public event Action<Civilization> CivilizationDisposed;
    public void InvokeCivilizationDisposed(Civilization civ) => CivilizationDisposed?.Invoke(civ);
}
