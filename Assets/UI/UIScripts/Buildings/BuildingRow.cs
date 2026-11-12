using UnityEngine.UIElements;

public class BuildingRow : VisualElement
{
    readonly StatCard buildingName;
    readonly StatCard position;
    readonly StatCard hp;
    readonly StatCard totalModules;

    public BuildingRow()
    {
        AddToClassList("list-view-row");

        buildingName = new StatCard("Name");
        Add(buildingName);

        position = new StatCard("Coordinates");
        Add(position);

        hp = new StatCard("Health");
        Add(hp);

        totalModules = new StatCard("Total Modules");
        Add(totalModules);
    }

    public void SetData(BuildingEntity building)
    {
        buildingName.Value = building.BuildingData.BuildingName;
        position.Value = $"{building.Position}";

        IHealth hpv = building.GetHealth();
        hp.Value = $"{hpv.HP:F0} / {hpv.MaxHP:F0}";

        totalModules.Value = $"{building.ModuleCount}";
    }
}
