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

    const float MIN_DEFENDER_MULTIPLIER = 0.1f;

    public void CreateCombatantTasks()
    {
        float enemyMilitaryPower = mm.EnemyCivilizationsAttackingPower();
        float selfMilitaryPower = csm.MilitaryPower;

        int civilizationsInWarCount = mm.CivilizationsInWar.Count;

        float attackerMultiplier = 0;
        if (civilizationsInWarCount > 0) attackerMultiplier = 1;

        float powerRatio = selfMilitaryPower / enemyMilitaryPower;

        float attackerPercent = Mathf.Clamp(powerRatio, 0, 0.8f) * attackerMultiplier;
        float defenderPercent = 1 - attackerPercent;

        int citizenCount = csm.CitizenCount;

        int maxCombatant;
        if (powerRatio > 2) maxCombatant = Mathf.FloorToInt(citizenCount * 0.75f);
        else maxCombatant = Mathf.FloorToInt(citizenCount * 0.5f);

        int defenders = Mathf.FloorToInt(Mathf.Max(citizenCount * MIN_DEFENDER_MULTIPLIER, citizenCount * defenderPercent));
        int attackers = maxCombatant - defenders;

        defenders -= mm.OngoingDefendingTaskCount;
        attackers -= mm.OngoingAttackingTaskCount;

       
        if(civilizationsInWarCount > 0)
        {
            int random = Random.Range(0, civilizationsInWarCount);
            Civilization selectedCivilization = mm.CivilizationsInWar.Values.ElementAt(random);

            for (int i = 0; i < attackers; i++)
            {
                AttackingCombatantSubTask task = new AttackingCombatantSubTask(30, selectedCivilization.BuildingManager.Queries.GetRandomBuilding());
                submitter.AddCitizenTask(task);
                mm.AddAttackingTask(task);
            }
        }

        for (int i = 0; i < defenders; i++)
        {
            DefendingCombatantSubTask task = new DefendingCombatantSubTask(30);
            submitter.AddCitizenTask(task);
            mm.AddDefendingTask(task);
        }
    }
}
