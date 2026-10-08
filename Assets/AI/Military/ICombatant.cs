using UnityEngine;

public interface IAttackable : IProvideHealth
{
    Vector3 GetPosition { get; }
    bool IsValid { get; }
}

public interface ICombatant : IAttackable
{
    float GetDamage { get; }
}
