using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Relation : IDisposable
{
    public ValidatedEventProperty<float> RelationProperty { get; private set; }
    public float RelationValue { get; private set; }
    public RelationStatus RelationStatus { get; private set; }
    readonly LocalCivilizationEvents localEvents;
    readonly CitizenRaceSO otherRace;

    const float ENEMY_REL = -600;
    const float OPPONENT_REL = -200;
    const float NEUTRAL_REL = 200;
    const float GOOD_REL = 600;
    const float FRIENDSHIP_REL = 1000;

    public Relation(float defaultRelationValue, LocalCivilizationEvents localEvents, CitizenRaceSO otherRace)
    {
        this.localEvents = localEvents ?? throw new ArgumentNullException(nameof(localEvents));
        this.otherRace = otherRace == null ? throw new ArgumentNullException(nameof(otherRace)) : otherRace;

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
        if (RelationValue < ENEMY_REL) RelationStatus = RelationStatus.Enemy;
        else if (RelationValue < OPPONENT_REL) RelationStatus = RelationStatus.Opponent;
        else if (RelationValue < NEUTRAL_REL) RelationStatus = RelationStatus.Neutral;
        else if (RelationValue < GOOD_REL) RelationStatus = RelationStatus.Good;
        else RelationStatus = RelationStatus.Friendship;
    }

    void OnRelationChanged(float value)
    {
        RelationValue = value;
        SetRelationStatus();

        localEvents.RelationEvents.InvokeRelationChanged(this);
    }

    public void Dispose()
    {
        RelationProperty.OnValueChanged -= OnRelationChanged;
    }
}
