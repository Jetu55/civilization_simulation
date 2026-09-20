using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingVisualizer : MonoBehaviour
{
    [Inject] GridEvents gridEvents;
    float gridSize;

    Dictionary<BlueprintEntity, GameObject> blueprints = new Dictionary<BlueprintEntity, GameObject>();
    Dictionary<BuildingEntity, GameObject> buildings = new Dictionary<BuildingEntity, GameObject>();

    [SerializeField] Material material;
    [SerializeField] Material blueprintMaterial;

    void OnDestroy()
    {
        gridEvents.OnEntityAdded -= HandleEntityAdded;
        gridEvents.OnEntityRemoved -= HandleEntityRemoved;
    }

    public void Init(float gridSize)
    {
        this.gridSize = gridSize;

        gridEvents.OnEntityAdded += HandleEntityAdded;
        gridEvents.OnEntityRemoved += HandleEntityRemoved;
    }

    private void HandleEntityAdded(IGridEntity entity)
    {
        if(entity is BlueprintEntity blueprint)
        {
            Vector3 worldPos = new Vector3(blueprint.Position.x * gridSize, 0, blueprint.Position.y * gridSize);
            GameObject blueprintGO = Instantiate(blueprint.Prefab, worldPos, Quaternion.identity);
            blueprintGO.GetComponent<Renderer>().sharedMaterial = blueprintMaterial;
            blueprints[blueprint] = blueprintGO;
        }
        else if(entity is BuildingEntity building)
        {
            Vector3 worldPos = new Vector3(building.Position.x * gridSize, 0, building.Position.y * gridSize);
            GameObject buildingGO = Instantiate(building.Prefab, worldPos, Quaternion.identity);
            building.BuildingDeterioration.AddRenderer(buildingGO.GetComponent<Renderer>());
            buildings[building] = buildingGO;

            //DrawSimpleTerritory(building, buildingGO);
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

    //Debug territory drawer
    private void DrawSimpleTerritory(BuildingEntity building, GameObject buildingGO)
    {
        int radius = building.BuildingData.TerritoryRadius;

        Vector3 center = new Vector3(building.Position.x * gridSize + building.Width * gridSize / 2, 0.01f, building.Position.y * gridSize + building.Height * gridSize / 2);
        GameObject territoryGO = GameObject.CreatePrimitive(PrimitiveType.Cube);

        int size = 0;
        if (building.Height % 2 == 0 || building.Width % 2 == 0) size = radius * 2;
        else size = 1 + radius * 2;

        int finalWidth = building.Width % 2 == 0 ? size + building.Width : size + building.Width - 1;
        int finalHeight = building.Height % 2 == 0 ? size + building.Height : size + building.Height - 1;

        territoryGO.transform.SetParent(buildingGO.transform);
        territoryGO.transform.position = center;
        territoryGO.transform.localScale = new Vector3(finalWidth * gridSize, 0.06f, finalHeight * gridSize);

        territoryGO.GetComponent<Renderer>().material = material;
        Destroy(territoryGO.GetComponent<Collider>());
    }
}
