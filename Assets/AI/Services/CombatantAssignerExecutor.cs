using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public class CombatantAssignerExecutor
{
    readonly MilitaryManager mm;
    readonly CivilizationStatManager csm;
    readonly ITaskSubmitter submitter;
    const float MIN_DEFENDER_MULTIPLIER = 0.03f;

    public CombatantAssignerExecutor(MilitaryManager mm, CivilizationStatManager csm, ITaskSubmitter submitter)
    {
        this.mm = mm;
        this.csm = csm;
        this.submitter = submitter;
    }



    public void CreateCombatantTasks()
    {
        int citizenCount = csm.CitizenCount;
        if (citizenCount == 0) return;

        int civilizationsInWarCount = mm.CivilizationsInWar.Count;

        int minDefenders = Mathf.FloorToInt(citizenCount * MIN_DEFENDER_MULTIPLIER);
        int desiredDefenders = minDefenders;
        int desiredAttackers = 0;

        if (civilizationsInWarCount > 0)
        {
            float enemyMilitaryPower = mm.EnemyCivilizationsAttackingPower();
            float selfMilitaryPower = csm.MilitaryPower;
            float powerRatio = enemyMilitaryPower > 0 ? selfMilitaryPower / enemyMilitaryPower : 2f;

            //ha gyengébb akkor több embert rendel harcolni
            int maxCombatants = powerRatio < 0.5f ? Mathf.FloorToInt(citizenCount * 0.5f) : Mathf.FloorToInt(citizenCount * 0.75f);

            float attackerRatio = Mathf.Clamp(powerRatio * 0.4f, 0.15f, 0.75f);
            float randomizer = Random.Range(0.9f, 1.1f);

            attackerRatio *= randomizer;

            float defenderRatio = 1 - attackerRatio;

            desiredDefenders = Mathf.Max(minDefenders, Mathf.FloorToInt(maxCombatants * defenderRatio));

            desiredAttackers = maxCombatants - desiredDefenders;
        }

        int defendersNeeded = Mathf.Max(0, desiredDefenders - mm.OngoingDefendingTaskCount);
        int attackersNeeded = Mathf.Max(0, desiredAttackers - mm.OngoingAttackingTaskCount);

        for (int i = 0; i < defendersNeeded; i++)
        {
            DefendingCombatantSubTask task = new DefendingCombatantSubTask(30);
            submitter.AddCitizenTask(task);
            mm.AddDefendingTask(task);
        }

        if (civilizationsInWarCount > 0 && attackersNeeded > 0)
        {
            List<Civilization> civsInWar = mm.CivilizationsInWar.Values.ToList();

            for (int i = 0; i < attackersNeeded; i++)
            {
                int random = Random.Range(0, civilizationsInWarCount);

                BuildingEntity targetBuilding = civsInWar[random].BuildingManager.Queries.GetRandomBuilding(true);

                if (targetBuilding != null)
                {
                    AttackingCombatantSubTask task = new AttackingCombatantSubTask(30, targetBuilding);
                    submitter.AddCitizenTask(task);
                    mm.AddAttackingTask(task);
                }
            }
        }
    }
}
