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
        //Nem kezd önszántából háborút és nem ront kapcsolatot ha már háborúznak
        if (mm.CivilizationsInWar.Count > 0) return;

        //Ez most csak ideiglenes, ami véletlenszerűen rontja egy civilzációval a kapcsolatot
        byte random1 = (byte)Random.Range(0, 2);
        byte rID = (byte)(40 * random1 + (byte)Random.Range(0, 40));
        Civilization civ = civilizationIdentifier.GetCivilization(rID);
        if (civ != null) rm.Relations[rID].RelationProperty.Value -= 200;

        foreach(Relation relation in rm.Relations.Values)
        {
            byte enemyCivId = relation.TargetId;
            if(relation.RelationValue <= -300 && !mm.CivilizationsInWar.ContainsKey(enemyCivId))
            {
                civilizationIdentifier.GetCivilization(enemyCivId).MilitaryManager.AddCivilizationToWar(id);
                mm.AddCivilizationToWar(enemyCivId);
                break;
            }
        }
    }
}
