using UnityEngine;
using System;

[Serializable]
public struct CitizenBaseStats
{
    [SerializeField] float maxHP;
    public float MaxHP => maxHP;

    [SerializeField] float moveSpeed;
    public float MoveSpeed => moveSpeed;

    [SerializeField] int strength;
    public int Strength => strength;

    [SerializeField] int agility;
    public int Agility => agility;

    [SerializeField] int intelligence;
    public int Intelligence => intelligence;

    [SerializeField] float resourceCapacity;
    public float ResourceCapacity => resourceCapacity;

    [SerializeField] float resourceGatherSpeedMultiplier;
    public float ResourceGatherSpeedMutliplier => resourceGatherSpeedMultiplier;

    [SerializeField] float constructionSpeed;
    public float ConstructionSpeed => constructionSpeed;
}


public struct CitizenStats
{
    const float BASE_DMG = 10;
    const float MOVEMENT_SPEED_AGILITY_ADDITIVE_BONUS = 0.15f;
    const float DMG_STRENGTH_BONUS_MULTIPLICATIVE_BONUS = 0.03f;
    const float MAXHP_STRENGTH_BONUS_ADDITIVE_BONUS = 8f;
    const float RESOURCE_GATHER_SPEED_AGILITY_ADDITIVE_BONUS = 0.075f;
    const float RESOURCE_CAPACITY_STRENGTH_BONUS = 0.5f;
    const float CONSTRUCTION_SPEED_INTELLIGENCE_BONUS = 0.4f;

    //HP
    private float hp;
    private float baseMaxHP;
    private float maxHP;

    public float MaxHP
    {
        get => maxHP;
        set
        {
            if (value <= 0) throw new Exception("Citizen max HP <= 0");
            float oldMaxHP = maxHP;
            maxHP = value;

            if (maxHP > oldMaxHP)
            {
                HP += maxHP - oldMaxHP;
            }
            else
            {
                HP = HP; // clamp
            }
        }
    }
    public float HP
    {
        get => hp;
        private set
        {
            hp = Mathf.Min(value, maxHP);
        }
    }

    //DMG
    private float dmg;
    private float dmgStrengthBonus;

    public float DMG => dmg * dmgStrengthBonus;

    //Speed
    private float movementSpeed;
    private float movementSpeedAgilityBonus;

    public float MovementSpeed => movementSpeed + movementSpeedAgilityBonus;

    //Other bonuses
    private float resourceCapacity;
    private float resourceCapacityStrengthBonus;
    public float ResourceCapacity => resourceCapacity + resourceCapacityStrengthBonus;

    private float resourceGatherSpeedMultiplier;
    private float resourceGatherSpeedAgilityBonus;
    public float ResourceGatherSpeedMultiplier => resourceGatherSpeedMultiplier + resourceGatherSpeedAgilityBonus;

    private float constructionSpeed;
    private float constructionSpeedIntelligenceBonus;
    public float ConstructionSpeed => constructionSpeed + constructionSpeedIntelligenceBonus;

    //Attributes
    private int strength;
    public int Strength
    {
        get => strength;
        private set
        {
            strength = value;
            MaxHP = baseMaxHP + strength * MAXHP_STRENGTH_BONUS_ADDITIVE_BONUS;
            dmgStrengthBonus = 1 + strength * DMG_STRENGTH_BONUS_MULTIPLICATIVE_BONUS;
            resourceCapacityStrengthBonus = strength * RESOURCE_CAPACITY_STRENGTH_BONUS;
        }
    }

    private int agility;
    public int Agility
    {
        get => agility;
        private set
        {
            agility = value;
            movementSpeedAgilityBonus = agility * MOVEMENT_SPEED_AGILITY_ADDITIVE_BONUS;
            resourceGatherSpeedAgilityBonus = agility * RESOURCE_GATHER_SPEED_AGILITY_ADDITIVE_BONUS;
        }
    }
    private int intelligence;
    public int Intelligence
    {
        get => intelligence;
        private set
        {
            intelligence = value;
            constructionSpeedIntelligenceBonus = intelligence * CONSTRUCTION_SPEED_INTELLIGENCE_BONUS;
        }
    }

    public void InitizalizeStats(CitizenBaseStats baseStats)
    {
        baseMaxHP = baseStats.MaxHP;
        MaxHP = baseStats.MaxHP;
        HP = MaxHP;
        dmg = BASE_DMG;
        movementSpeed = baseStats.MoveSpeed;

        Strength = baseStats.Strength;
        Agility = baseStats.Agility;
        Intelligence = baseStats.Intelligence;

        constructionSpeed = baseStats.ConstructionSpeed;
        resourceGatherSpeedMultiplier = baseStats.ResourceGatherSpeedMutliplier;
        resourceCapacity = baseStats.ResourceCapacity;
    }

    public void AddHP(float amount)
    {
        HP += amount;
    }

    public bool RemoveHP(float amount)
    {
        HP -= amount;
        return HP <= 0;
    }

    public void ChangeDMG(float dmg)
    {
        this.dmg = dmg;
    }

    public void ChangeMovementSpeed(float speed)
    {
        movementSpeed = speed;
    }

    public void AddStrength(int amount)
    {
        Strength += amount;
    }

    public void AddAgility(int amount)
    {
        Agility += amount;
    }

    public void AddIntelligence(int amount)
    {
        Intelligence += amount;
    }

    public string WriteStats()
    {
        return
            $"=== Citizen Stats ===\n" +
            $"HP: {HP} / {MaxHP}\n" +
            $"DMG: {DMG}\n" +
            $"Movement Speed: {MovementSpeed}\n" +
            $"Strength: {Strength}\n" +
            $"Agility: {Agility}\n" +
            $"Intelligence: {Intelligence}\n" +
            $"Resource Capacity: {ResourceCapacity}\n" +
            $"Resource Gather Speed: {ResourceGatherSpeedMultiplier}\n" +
            $"Construction Speed: {ConstructionSpeed}\n";
    }
}
