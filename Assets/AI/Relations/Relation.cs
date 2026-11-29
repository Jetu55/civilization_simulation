using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Relation : IDisposable
{
    public ValidatedEventProperty<float> RelationProperty { get; }
    public CitizenRaceSO TargetRace { get; }
    public byte TargetId { get; }
    public float RelationValue { get; private set; }
    public RelationStatus RelationStatus { get; private set; }

    readonly LocalCivilizationEvents localEvents;

    const float ENEMY_REL = -600;
    const float OPPONENT_REL = -200;
    const float NEUTRAL_REL = 200;
    const float GOOD_REL = 600;
    const float FRIENDSHIP_REL = 1000;

    public Relation(float defaultRelationValue, LocalCivilizationEvents localEvents, CivilizationData data)
    {
        this.localEvents = localEvents ?? throw new ArgumentNullException(nameof(localEvents));
        if(data == null) throw new ArgumentNullException(nameof(data));
        TargetRace = data.RaceSO;
        TargetId = data.ID;

        RelationProperty = new ValidatedEventProperty<float>(defaultRelationValue, RelationPropertyValidation);
        RelationProperty.OnValueChanged += OnRelationChanged;

        RelationValue = RelationProperty.Value;
        SetRelationStatus();
    }

    float RelationPropertyValidation(float relationValue)
    {
        return Mathf.Clamp(relationValue, -1000, 1000);
    }

    void SetRelationStatus()
    {
        if (RelationValue < ENEMY_REL) RelationStatus = RelationStatus.Hostile;
        else if (RelationValue < OPPONENT_REL) RelationStatus = RelationStatus.Unfriendly;
        else if (RelationValue < NEUTRAL_REL) RelationStatus = RelationStatus.Neutral;
        else if (RelationValue < GOOD_REL) RelationStatus = RelationStatus.Cooperative;
        else RelationStatus = RelationStatus.Friendly;
    }

    void OnRelationChanged(float value)
    {
        RelationValue = value;
        SetRelationStatus();

        localEvents.Relation.InvokeRelationChanged(this);
    }

    public void Dispose()
    {
        RelationProperty.OnValueChanged -= OnRelationChanged;
    }
}
