using System;
using System.Collections.Generic;

public class RelationManager : IDisposable
{
    public Dictionary<Civilization, Relation> Relations { get; private set; } = new();
    readonly CitizenRaceSO ownRace;
    readonly GlobalCivilizationEvents globalEvents;
    readonly LocalCivilizationEvents localEvents;

    public RelationManager(List<Civilization> civList, CitizenRaceSO race, GlobalCivilizationEvents globalEvents, LocalCivilizationEvents localEvents)
    {
        this.ownRace = race == null ? throw new ArgumentNullException(nameof(race)) : race;
        this.globalEvents = globalEvents ?? throw new ArgumentNullException(nameof(globalEvents));
        this.localEvents = localEvents ?? throw new ArgumentNullException(nameof(localEvents));

        foreach (Civilization otherCiv in civList) InitCivilizationRelations(otherCiv);

        globalEvents.CivilizationCreated += OnCivilizationCreated;
        globalEvents.CivilizationDisposed += OnCivilizationDisposed;
    }

    void InitCivilizationRelations(Civilization otherCiv)
    {
        Relations[otherCiv] = new Relation(ownRace.GetDefaultRaceRelations(otherCiv.Data.RaceSO), localEvents, otherCiv.Data.RaceSO);
    }

    void OnCivilizationCreated(Civilization civ)
    {
        InitCivilizationRelations(civ);
    }

    void OnCivilizationDisposed(Civilization civ)
    {
        Relations.TryGetValue(civ, out Relation relations);
        relations.Dispose();
        Relations.Remove(civ);
    }

    public void Dispose()
    {
        foreach (Relation relation in Relations.Values) relation.Dispose();

        globalEvents.CivilizationCreated -= OnCivilizationCreated;
        globalEvents.CivilizationDisposed -= OnCivilizationDisposed;
    }
}
