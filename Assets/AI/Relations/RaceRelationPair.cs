using System;
using UnityEngine;

[Serializable]
public struct RaceRelationPair
{
    [SerializeField] CitizenRaceSO targetRace;
    [SerializeField][Range(-1000, 1000)] float defaultRelation;

    public readonly CitizenRaceSO TargetRace => targetRace;
    public readonly float DefaultRelation => defaultRelation;
}
