using System;

public class GlobalCivilizationEvents
{
    public event Action<byte> CivilizationCreated;
    public void InvokeCivilizationCreated(byte civId) => CivilizationCreated?.Invoke(civId);


    public event Action<byte> CivilizationDisposed;
    public void InvokeCivilizationDisposed(byte civId) => CivilizationDisposed?.Invoke(civId);
}
