using UnityEngine;

public class StartConflictRoutine : IRoutine
{
    readonly RelationManager rm;
    readonly MilitaryManager mm;
    readonly ICivilizationIdentifier civilizationIdentifier;
    readonly byte id;

    public StartConflictRoutine(RelationManager rm, MilitaryManager mm, ICivilizationIdentifier civilizationIdentifier, byte id)
    {
        this.rm = rm;
        this.mm = mm;
        this.civilizationIdentifier = civilizationIdentifier;
        this.id = id;
    }

    public float RunFrequency => 60;

    public void RunRoutine()
    {
        //Nem kezd önszántából háborút ha már háborúznak
        if (mm.CivilizationsInWar.Count > 0) return;
        Debug.LogWarning("HÁBORÓ HUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUU");
        foreach(Relation relation in rm.Relations.Values)
        {
            byte enemyCivId = relation.TargetId;
            if(relation.RelationValue <= 1000 && !mm.CivilizationsInWar.ContainsKey(enemyCivId))
            {
                civilizationIdentifier.GetCivilization(enemyCivId).MilitaryManager.AddCivilizationToWar(id);
                mm.AddCivilizationToWar(enemyCivId);
                break;
            }
        }
    }
}
