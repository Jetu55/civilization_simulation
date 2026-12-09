using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class MilitaryManager : IDisposable
{
    readonly LocalCivilizationEvents localEvents;
    readonly GlobalCivilizationEvents globalEvents;

    readonly ICivilizationIdentifier civIdentifier;
    public Dictionary<byte, Civilization> CivilizationsInWar { get; } = new Dictionary<byte, Civilization>();

    public Dictionary<CitizenEntity, Combatant> AttackingCombatants { get; } = new Dictionary<CitizenEntity, Combatant>();

    public Dictionary<CitizenEntity, Combatant> DefendingCombatants { get; } = new Dictionary<CitizenEntity, Combatant>();
    HashSet<Combatant> CombatantsAlreadyEngagedByDefenders { get; } = new HashSet<Combatant>();
    HashSet<Combatant> EnemyCombatantsThatAttackedAFriendly { get; } = new HashSet<Combatant>();
    HashSet<ICitizenTask> OngoingAttackingTasks { get; } = new HashSet<ICitizenTask>(); //this is not the same as AttackingCombatants, this contains yet unclaimed tasks
    public int OngoingAttackingTaskCount => OngoingAttackingTasks.Count;
    HashSet<ICitizenTask> OngoingDefendingTasks { get; } = new HashSet<ICitizenTask>();
    public int OngoingDefendingTaskCount => OngoingDefendingTasks.Count;

    public MilitaryManager(LocalCivilizationEvents localEvents, ICivilizationIdentifier civilizationIdentifier,
        GlobalCivilizationEvents globalEvents)
    {
        this.localEvents = localEvents ?? throw new ArgumentNullException(nameof(localEvents));
        civIdentifier = civilizationIdentifier ?? throw new ArgumentNullException(nameof(civilizationIdentifier));
        this.globalEvents = globalEvents ?? throw new ArgumentNullException(nameof(globalEvents));

        globalEvents.CivilizationDisposed += RemoveCivilizationFromWar;

        localEvents.Military.EnemyAttackedAFriendly += OnEnemyAttackedAFriendly;
    }

    public float EnemyCivilizationsAttackingPower()
    {
        float sum = 0f;
        foreach(Civilization civ in CivilizationsInWar.Values)
        {
            sum += civ.CivStatManager.MilitaryPower;
        }
        return sum;
    }

    public void Dispose()
    {
        globalEvents.CivilizationDisposed -= RemoveCivilizationFromWar;

        localEvents.Military.EnemyAttackedAFriendly -= OnEnemyAttackedAFriendly;
    }

    public void AddCitizenAsAttackingCombatant(CitizenEntity citizen, Combatant combatant)
    {
        AttackingCombatants[citizen] = combatant;
        localEvents.Military.InvokeCitizenJoinedAsAttackingCombatant(citizen, combatant);
    }

    public void RemoveCitizenFromAttackingCombatants(CitizenEntity citizen)
    {
        if (AttackingCombatants.TryGetValue(citizen, out Combatant combatant))
        {
            AttackingCombatants.Remove(citizen);
            localEvents.Military.InvokeCitizenRetiredFromAttackingCombatant(citizen, combatant);
        }
    }

    public void AddCitizenAsDefendingCombatant(CitizenEntity citizen, Combatant combatant)
    {
        DefendingCombatants[citizen] = combatant;
        localEvents.Military.InvokeCitizenJoinedAsDefendingCombatant(citizen, combatant);
    }

    public void RemoveCitizenFromDefendingCombatants(CitizenEntity citizen)
    {
        if (DefendingCombatants.TryGetValue(citizen, out Combatant combatant))
        {
            DefendingCombatants.Remove(citizen);
            localEvents.Military.InvokeCitizenRetiredFromDefendingCombatant(citizen, combatant);
        }
    }

    public Combatant GetTargetForDefender(CitizenEntity friendly, Func<CitizenEntity, IAttackable, int> distanceCalc, int detectionRange)
    {
        //using (PerformanceLogger.Sample("MilitaryManager.GetTargetForDefender"))
        {
            Combatant candidate = null;
            foreach(Civilization civ in CivilizationsInWar.Values)
            {
                foreach(Combatant combatant in civ.MilitaryManager.AttackingCombatants.Values)
                {
                    if(distanceCalc(friendly, combatant.Entity) <= detectionRange)
                    {
                        if (!CombatantsAlreadyEngagedByDefenders.Contains(combatant)) return combatant;
                        else if (candidate == null || combatant.Type < candidate.Type) candidate = combatant;
                    }
                }
            }
            if (candidate != null) return candidate;

            int counter = 0;
            int random = Random.Range(0, EnemyCombatantsThatAttackedAFriendly.Count);
            foreach(Combatant combatant in EnemyCombatantsThatAttackedAFriendly)
            {
                if (counter == random) return combatant;
                else counter++;
            }

            return null;
        }
    }

    public void RemoveCombatantFromDefenderEngagements(Combatant combatant) => CombatantsAlreadyEngagedByDefenders.Remove(combatant);

    public void AddCombatantToDefenderEngagements(Combatant combatant) => CombatantsAlreadyEngagedByDefenders.Add(combatant);

    public void AddCivilizationToWar(byte civId)
    {
        CivilizationsInWar[civId] = civIdentifier.GetCivilization(civId);
        localEvents.Military.InvokeCivilizationStartedWar(civId);
    }

    public void RemoveCivilizationFromWar(byte civId)
    {
        if(CivilizationsInWar.Remove(civId))
        {
            localEvents.Military.InvokeCivilizationMadePeace(civId);
        }
    }

    public void AddAttackingTask(ICitizenTask task)
    {
        OngoingAttackingTasks.Add(task);
        task.TaskEnded += OnAttackingTaskEnded;
    }

    public void AddDefendingTask(ICitizenTask task)
    {
        OngoingDefendingTasks.Add(task);
        task.TaskEnded += OnDefendingTaskEnded;
    }

    void OnAttackingTaskEnded(ICitizenTask task, TaskResult _)
    {
        task.TaskEnded -= OnAttackingTaskEnded;
        OngoingAttackingTasks.Remove(task);
    }

    void OnDefendingTaskEnded(ICitizenTask task, TaskResult _)
    {
        task.TaskEnded -= OnDefendingTaskEnded;
        OngoingDefendingTasks.Remove(task);
    }

    void OnEnemyAttackedAFriendly(Combatant combatant)
    {
        if(EnemyCombatantsThatAttackedAFriendly.Add(combatant))
        {
            combatant.CombatantEnded += OnCombatantEnded;
        }
    }

    void OnCombatantEnded(Combatant combatant)
    {
        combatant.CombatantEnded -= OnCombatantEnded;
        EnemyCombatantsThatAttackedAFriendly.Remove(combatant);
    }
}