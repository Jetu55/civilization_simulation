using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingVisualizer : MonoBehaviour
{
    private GridEvents gridEvents;
    private float gridSize;

    private Dictionary<BuildingEntity, GameObject> buildings = new Dictionary<BuildingEntity, GameObject>();

    public void Init(GridEvents gridEvents, float gridSize)
    {
        if (gridEvents == null) throw new System.ArgumentNullException(nameof(gridEvents));

        this.gridEvents = gridEvents;
        this.gridSize = gridSize;

        gridEvents.OnEntityAdded += HandleEntityAdded;
        gridEvents.OnEntityRemoved += HandleEntityRemoved;
    }

    private void HandleEntityAdded(IGridEntity entity)
    {
        if(entity is BuildingEntity building)
        {
            Vector3 worldPos = new Vector3(building.Position.x * gridSize, 0, building.Position.y * gridSize);
            GameObject buildingGO = Instantiate(building.BuildingData.Prefab, worldPos, Quaternion.identity);

            buildings.Add(building, buildingGO);

            DrawSimpleTerritory(building);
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
    }

    private void DrawSimpleTerritory(BuildingEntity building)
    {
        int radius = building.BuildingData.TerritoryRadius;
        //Ez még rossz
        Vector3 center = new Vector3(building.Position.x * gridSize + gridSize/2 + (int)radius/2, 0.01f, building.Position.y * gridSize + gridSize / 2 + (int)radius / 2);
        GameObject territoryGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
        territoryGO.transform.position = center;
        territoryGO.transform.localScale = new Vector3(1+radius * 2 * gridSize, 0.06f, 1+radius * 2 * gridSize);
        territoryGO.GetComponent<Renderer>().material.color = new Color(1, 0, 0, 1);
        Destroy(territoryGO.GetComponent<Collider>());
    }
}
