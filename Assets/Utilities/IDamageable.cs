using System;
using UnityEngine;

public interface IDamageable
{
    public void TakeDamage(float damage);
}

public interface IHealth : IDamageable
{
    public event Action<float> MaxHPChanged;
    public float MaxHP { get; }

    public event Action<float> HPChanged;
    public float HP { get; }
    public event Action<IHealth> Died;
    public void ChangeBaseMaxHealth(float maxHp);
    public void AddHealth(float health);
}

public interface IProvideHealth : IDamageable
{
    public IHealth GetHealth();
}
