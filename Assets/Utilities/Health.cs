using System;
using UnityEngine;

public class Health : IHealth, IDisposable
{
    public event Action<float> MaxHPChanged;
    public event Action<float> HPChanged;
    public event Action<IHealth> Died;

    public ModifiableStat MaxHealthStat { get; private set; }
    public float MaxHP => MaxHealthStat.Value;

    float hp;
    public float HP
    {
        get => hp;
        private set
        {
            if(value != hp)
            {
                hp = Mathf.Clamp(value, 0, MaxHealthStat.Value);
                HPChanged?.Invoke(hp);
                if(hp <= 0)
                {
                    Died?.Invoke(this);
                }
            }
        }
    }
    public Health(float maxHp, float hp)
    {
        MaxHealthStat = new ModifiableStat(maxHp);
        MaxHealthStat.ValueChanged += OnMaxHPChanged;
        Died += OnDied;
        HP = hp;
    }

    public Health(float maxHp) : this(maxHp, maxHp)
    {
    }

    public void ChangeBaseMaxHealth(float maxHp)
    {
        MaxHealthStat.SetBaseValue(maxHp);
        HP = HP;
    }

    public void AddHealth(float health)
    {
        HP += health;
    }

    public void TakeDamage(float damage)
    {
        HP -= damage;
    }

    public void Dispose()
    {
        MaxHealthStat.ValueChanged -= OnMaxHPChanged;
        Died -= OnDied;
    }

    void OnDied(IHealth _) => Dispose();

    void OnMaxHPChanged(float value)
    {
        HP = HP;
        MaxHPChanged?.Invoke(value);
    }
}
