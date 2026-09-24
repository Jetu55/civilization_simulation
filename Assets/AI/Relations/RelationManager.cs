using System;
using System.Collections.Generic;

public class RelationManager : IDisposable
{
    public Dictionary<byte, Relation> Relations { get; } = new();
    readonly CitizenRaceSO ownRace;
    readonly GlobalCivilizationEvents globalEvents;
    readonly LocalCivilizationEvents localEvents;
    readonly byte ownId;

    public RelationManager(List<Civilization> civList, CivilizationData civData, GlobalCivilizationEvents globalEvents, LocalCivilizationEvents localEvents)
    {
        if (civData == null) throw new ArgumentNullException(nameof(civData));
        this.ownRace = civData.RaceSO;
        this.globalEvents = globalEvents ?? throw new ArgumentNullException(nameof(globalEvents));
        this.localEvents = localEvents ?? throw new ArgumentNullException(nameof(localEvents));
        ownId = civData.ID;

        foreach (Civilization otherCiv in civList) InitCivilizationRelations(otherCiv);

        globalEvents.CivilizationCreated += OnCivilizationCreated;
        globalEvents.CivilizationDisposed += OnCivilizationDisposed;
    }

    void InitCivilizationRelations(Civilization otherCiv)
    {
        if (otherCiv.Data.ID == ownId) return;
        Relations[otherCiv.Data.ID] = new Relation(ownRace.GetDefaultRaceRelations(otherCiv.Data.RaceSO), localEvents, otherCiv.Data);
    }

    void OnCivilizationCreated(Civilization civ)
    {
        InitCivilizationRelations(civ);
    }

    void OnCivilizationDisposed(Civilization civ)
    {
        if (Relations.TryGetValue(civ.Data.ID, out Relation relations))
        {
            relations.Dispose();
            Relations.Remove(civ.Data.ID);
        }
    }

    public void Dispose()
    {
        foreach (Relation relation in Relations.Values) relation.Dispose();

        globalEvents.CivilizationCreated -= OnCivilizationCreated;
        globalEvents.CivilizationDisposed -= OnCivilizationDisposed;
    }
}
