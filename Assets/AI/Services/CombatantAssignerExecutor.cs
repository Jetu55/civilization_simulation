using System.Linq;
using UnityEngine;

public class CombatantAssignerExecutor
{
    readonly MilitaryManager mm;
    readonly CivilizationStatManager csm;
    readonly ITaskSubmitter submitter;

    public CombatantAssignerExecutor(MilitaryManager mm, CivilizationStatManager csm, ITaskSubmitter submitter)
    {
        this.mm = mm;
        this.csm = csm;
        this.submitter = submitter;
    }

    const float MIN_DEFENDER_MULTIPLIER = 0.2f;

    public void CreateCombatantTasks()
    {
        float enemyMilitaryPower = mm.EnemyCivilizationsAttackingPower();
        float selfMilitaryPower = csm.MilitaryPower;

        float attackerMultiplier = 0;
        if (mm.CivilizationsInWar.Count > 0) attackerMultiplier = 1;

        float powerRatio = selfMilitaryPower / enemyMilitaryPower;

        float attackerPercent = Mathf.Clamp(powerRatio, 0, 0.8f) * attackerMultiplier;
        float defenderPercent = 1 - attackerPercent;

        int citizenCount = csm.CitizenCount;

        int maxCombatant = 0;
        if (powerRatio > 2) maxCombatant = Mathf.FloorToInt(citizenCount * 0.75f);
        else maxCombatant = Mathf.FloorToInt(citizenCount * 0.5f);

        int defenders = Mathf.FloorToInt(Mathf.Max(citizenCount * MIN_DEFENDER_MULTIPLIER, citizenCount * defenderPercent));
        int attackers = maxCombatant - defenders;

        defenders -= mm.DefendingCombatants.Count;
        attackers -= mm.AttackingCombatants.Count;

        int random = Random.Range(0, mm.CivilizationsInWar.Count);
        Civilization selectedCivilization = mm.CivilizationsInWar.Values.ElementAt(random);

        for (int i = 0; i < attackers; i++)
        {
            submitter.AddCitizenTask(new AttackingCombatantSubTask(30, selectedCivilization.BuildingManager.Queries.GetRandomBuilding()));
        }

        for (int i = 0; i < defenders; i++)
        {
            submitter.AddCitizenTask(new DefensiveCombatantSubTask(30));
        }
    }
}
