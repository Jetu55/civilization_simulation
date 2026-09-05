using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CitizenAttributeBonues", menuName = "Civilization/CitizenAttributeBonusesSO")]
public class CitizenAttributeBonusesSO : ScriptableObject
{
    [SerializeField] private float baseDmg = 10f;
    [SerializeField] private float movementSpeedAgilityAdditiveBonus = 0.15f;
    [SerializeField] private float dmgStrengthBonusMultiplicativeBonus = 0.03f;
    [SerializeField] private float maxHpStrengthBonusAdditiveBonus = 8f;
    [SerializeField] private float resourceGatherSpeedAgilityAdditiveBonus = 0.075f;
    [SerializeField] private float resourceCapacityStrengthBonus = 0.5f;
    [SerializeField] private float constructionSpeedIntelligenceBonus = 0.4f;
    [SerializeField] private float maxHungerStrengthMultiplicativeBonus = 0.2f;
    [SerializeField] private float hungerRateStrengthAdditiveNegativeBonus = 0.35f;

    public float BaseDmg => baseDmg;
    public float MovementSpeedAgilityAdditiveBonus => movementSpeedAgilityAdditiveBonus;
    public float DmgStrengthBonusMultiplicativeBonus => dmgStrengthBonusMultiplicativeBonus;
    public float MaxHpStrengthBonusAdditiveBonus => maxHpStrengthBonusAdditiveBonus;
    public float ResourceGatherSpeedAgilityAdditiveBonus => resourceGatherSpeedAgilityAdditiveBonus;
    public float ResourceCapacityStrengthBonus => resourceCapacityStrengthBonus;
    public float ConstructionSpeedIntelligenceBonus => constructionSpeedIntelligenceBonus;
    public float MaxHungerStrengthMultiplicativeBonus => maxHungerStrengthMultiplicativeBonus;
    public float HungerRateStrengthAdditiveNegativeBonus => hungerRateStrengthAdditiveNegativeBonus;
}
