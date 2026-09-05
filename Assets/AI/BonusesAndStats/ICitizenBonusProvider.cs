using System;

public interface ICitizenBonusProvider
{
    event Action<CitizenBonusData> BonusChanged;
    event Action<ICitizenBonusProvider> Disposed;

    CitizenBonusData CitizenBonusData { get; }
}

public interface ICivilizationBonusProvider
{
    event Action<CivilizationBonusData> BonusChanged;
    event Action<ICivilizationBonusProvider> Disposed;

    CivilizationBonusData CivBonusData { get; }
}
