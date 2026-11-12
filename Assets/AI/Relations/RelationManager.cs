using System;
using System.Collections.Generic;
using UnityEngine;

public class RelationManager : IDisposable
{
    public Dictionary<byte, Relation> Relations { get; } = new();
    readonly CitizenRaceSO ownRace;
    readonly GlobalCivilizationEvents globalEvents;
    readonly LocalCivilizationEvents localEvents;
    readonly ICivilizationIdentifier civilizationIdentifier;
    readonly byte ownId;

    public RelationManager(IReadOnlyCollection<byte> civIds, CivilizationData civData,
        GlobalCivilizationEvents globalEvents, LocalCivilizationEvents localEvents,
        ICivilizationIdentifier civilizationIdentifier
        )
    {
        if (civData == null) throw new ArgumentNullException(nameof(civData));
        this.ownRace = civData.RaceSO;
        this.globalEvents = globalEvents ?? throw new ArgumentNullException(nameof(globalEvents));
        this.localEvents = localEvents ?? throw new ArgumentNullException(nameof(localEvents));
        ownId = civData.ID;
        this.civilizationIdentifier = civilizationIdentifier ?? throw new ArgumentNullException(nameof(civilizationIdentifier));

        foreach (byte civId in civIds) InitCivilizationRelations(civId);

        globalEvents.CivilizationCreated += OnCivilizationCreated;
        globalEvents.CivilizationDisposed += OnCivilizationDisposed;

        localEvents.Military.CivilizationStartedWar += OnCivilizationStartedWar;
        localEvents.Military.CivilizationMadePeace += OnCivilizationMadePeace;
    }

    public bool TryGetRelationValue(byte civId, out float relationValue)
    {
        if (Relations.TryGetValue(civId, out Relation value))
        {
            relationValue = value.RelationValue;
            return true;
        }

        relationValue = -1;
        return false;
    }

    public bool TryGetRelationStatus(byte civId, out RelationStatus status)
    {
        if (Relations.TryGetValue(civId, out Relation value))
        {
            status = value.RelationStatus;
            return true;
        }

        status = RelationStatus.Enemy;
        return false;
    }

    public bool TryAddRelationValue(byte civId, float amount)
    {
        if (Relations.TryGetValue(civId, out Relation value))
        {
            value.RelationProperty.Value += amount;
            return true;
        }
        Debug.LogError("[RelationManager] Civ is not inside the Relations dict");
        return false;
    }

    void InitCivilizationRelations(byte civId)
    {
        if (civId == ownId) return;
        Civilization civ = civilizationIdentifier.GetCivilization(civId);
        Relations[civId] = new Relation(ownRace.GetDefaultRaceRelations(civ.Data.RaceSO), localEvents, civ.Data);
    }

    void OnCivilizationCreated(byte civId)
    {
        InitCivilizationRelations(civId);
    }

    void OnCivilizationDisposed(byte civId)
    {
        if (Relations.TryGetValue(civId, out Relation relations))
        {
            relations.Dispose();
            Relations.Remove(civId);
        }
    }

    void OnCivilizationStartedWar(byte civId) => TryAddRelationValue(civId, -800);

    void OnCivilizationMadePeace(byte civId) => TryAddRelationValue(civId, 800);

    public void Dispose()
    {
        foreach (Relation relation in Relations.Values) relation.Dispose();

        globalEvents.CivilizationCreated -= OnCivilizationCreated;
        globalEvents.CivilizationDisposed -= OnCivilizationDisposed;

        localEvents.Military.CivilizationStartedWar -= OnCivilizationStartedWar;
        localEvents.Military.CivilizationMadePeace -= OnCivilizationMadePeace;
    }
}
