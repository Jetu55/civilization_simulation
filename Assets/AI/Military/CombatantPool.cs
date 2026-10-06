using UnityEngine.Pool;

public static class CombatantPool
{
    static ObjectPool<Combatant> combatantPool;

    public static Combatant Get(IDamageable entity)
    {
        if (combatantPool == null) InitPool();
        
        Combatant combatant = combatantPool.Get();
        combatant.Entity = entity;
        
        return combatant;
    }

    public static void Release(Combatant combatant)
    {
        if (combatantPool == null) InitPool();
        combatantPool.Release(combatant);
    }

    static void InitPool()
    {
        combatantPool = new ObjectPool<Combatant>(
            OnCreate,
            OnGet,
            OnRelease,
            null,
            collectionCheck: false
            );
    }

    static Combatant OnCreate() => new Combatant();

    static void OnGet(Combatant combatant) => combatant.ResetForReuse();
    static void OnRelease(Combatant combatant) => combatant.ClearRuntimeState();
}
