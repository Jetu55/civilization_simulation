using UnityEngine;

public interface IAttackable : IProvideHealth
{
    Vector3 GetPosition { get; }
    Vector2Int GetGridPosition { get; }
    bool IsValid { get; }
    void TakeCombatDamage(Combatant combatant, float damage);
}

public interface ICombatant : IAttackable
{
    float GetDamage { get; }
}
