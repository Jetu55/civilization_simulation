using UnityEngine.UIElements;

public class RelationRow : VisualElement
{
    readonly StatCard civName;
    readonly StatCard race;
    readonly StatCard relationValue;
    readonly StatCard relationStatus;
    readonly StatCard warStatus;

    public RelationRow()
    {
        AddToClassList("list-view-row");

        civName = new StatCard("Name");
        Add(civName);

        race = new StatCard("Race");
        Add(race);

        relationValue = new StatCard("Value");
        Add(relationValue);

        relationStatus = new StatCard("Status");
        Add(relationStatus);

        warStatus = new StatCard("Conflict Status");
        Add(warStatus);
    }

    public void SetData(Relation relation, string civName, bool isInWar)
    {
        this.civName.Value = civName;
        race.Value = relation.TargetRace.RaceName;
        relationValue.Value = $"{relation.RelationValue:F0}";
        relationStatus.Value = relation.RelationStatus.ToString();
        warStatus.Value = isInWar ? "In War" : "In Peace";
    }
}
