using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingVisualizer : MonoBehaviour
{
    [Inject] GridEvents gridEvents;

    readonly Dictionary<BlueprintEntity, GameObject> blueprints = new Dictionary<BlueprintEntity, GameObject>();
    readonly Dictionary<BuildingEntity, GameObject> buildings = new Dictionary<BuildingEntity, GameObject>();
    readonly Dictionary<BuildingEntity, BuildingDeteriorationVisualizer> deteriorationVisualizers = new Dictionary<BuildingEntity, BuildingDeteriorationVisualizer>();

    [SerializeField] Material blueprintMaterial;

    void OnDestroy()
    {
        gridEvents.OnEntityAdded -= HandleEntityAdded;
        gridEvents.OnEntityRemoved -= HandleEntityRemoved;
        foreach(BuildingDeteriorationVisualizer visualizer in  deteriorationVisualizers.Values )
        {
            visualizer.Dispose();
        }
    }

    public void Init()
    {
        gridEvents.OnEntityAdded += HandleEntityAdded;
        gridEvents.OnEntityRemoved += HandleEntityRemoved;
    }

    private void HandleEntityAdded(IGridEntity entity)
    {
        if(entity is BlueprintEntity blueprint)
        {
            Vector3 worldPos = new Vector3(blueprint.Position.x, 0, blueprint.Position.y);
            GameObject blueprintGO = Instantiate(blueprint.Prefab, worldPos, Quaternion.identity);
            blueprintGO.GetComponent<Renderer>().sharedMaterial = blueprintMaterial;
            blueprints[blueprint] = blueprintGO;
        }
        else if(entity is BuildingEntity building)
        {
            Vector3 worldPos = new Vector3(building.Position.x, 0, building.Position.y);
            GameObject buildingGO = Instantiate(building.Prefab, worldPos, Quaternion.identity);
            BuildingDeteriorationVisualizer visualizer = new BuildingDeteriorationVisualizer(building.HP, buildingGO.GetComponent<Renderer>());
            deteriorationVisualizers[building] = visualizer;
            buildings[building] = buildingGO;
        }
    }

    private void HandleEntityRemoved(IGridEntity entity)
    {
        if (entity is BuildingEntity building)
        {
            if (buildings.TryGetValue(building, out GameObject buildingGO))
            {
                Destroy(buildingGO);
                buildings.Remove(building);
                deteriorationVisualizers[building].Dispose();
                deteriorationVisualizers.Remove(building);
            }
        }
        else if (entity is BlueprintEntity blueprint)
        {
            if (blueprints.TryGetValue(blueprint, out GameObject buildingGO))
            {
                Destroy(buildingGO);
                blueprints.Remove(blueprint);
            }
        }
    }
}
