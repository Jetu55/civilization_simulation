using System;
using UnityEngine;

public class Health : IHealth, IDisposable
{
    public event Action<float> MaxHPChanged;
    public event Action<float> HPChanged;
    public event Action<IHealth> Died;

    public ModifiableStat MaxHealth { get; private set; }
    public float MaxHP => MaxHealth.Value;

    float hp;
    public float HP
    {
        get => hp;
        private set
        {
            if(value != hp)
            {
                hp = Mathf.Clamp(value, 0, MaxHealth.Value);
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
        MaxHealth = new ModifiableStat(maxHp);
        MaxHealth.ValueChanged += OnMaxHPChanged;
        HP = hp;
    }

    public Health(float maxHp) : this(maxHp, maxHp)
    {
    }

    public void ChangeBaseMaxHealth(float maxHp)
    {
        MaxHealth.SetBaseValue(maxHp);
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
        MaxHealth.ValueChanged -= OnMaxHPChanged;
    }

    private void OnMaxHPChanged(float value)
    {
        HP = HP;
        MaxHPChanged?.Invoke(value);
    }
}
