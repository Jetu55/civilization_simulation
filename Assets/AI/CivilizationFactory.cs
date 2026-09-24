using System.Collections.Generic;
using System;
using UnityEngine;

public class CivilizationFactory
{
    readonly List<Civilization> civList;
    readonly List<BuildingDataSO> defaultBuildingsList;
    readonly TerritoryVisualizer territoryVisualizer;
    readonly GridSystem gridSystem;
    public GlobalCivilizationEvents GlobalEvents { get; }
    public SpatialEntityRegistry EntityRegistry { get; }

    public CivilizationFactory(List<Civilization> civList, List<BuildingDataSO> defaultBuildingsList,
        GlobalCivilizationEvents globalEvents, SpatialEntityRegistry entityRegistry,
        TerritoryVisualizer territoryVisualizer, GridSystem gridSystem
        )
    {
        this.civList = civList ?? throw new ArgumentNullException(nameof(civList));
        this.defaultBuildingsList = defaultBuildingsList ?? throw new ArgumentNullException(nameof(defaultBuildingsList));
        this.GlobalEvents = globalEvents ?? throw new ArgumentNullException(nameof(globalEvents));
        this.EntityRegistry = entityRegistry ?? throw new ArgumentNullException(nameof(entityRegistry));
        this.territoryVisualizer = territoryVisualizer == null ? throw new ArgumentNullException(nameof(territoryVisualizer)) : territoryVisualizer;
        this.gridSystem = gridSystem ?? throw new ArgumentNullException(nameof(gridSystem));
    }

    public RelationManager CreateRelationManager(CivilizationData civData, LocalCivilizationEvents localEvents) => new RelationManager(civList, civData, GlobalEvents, localEvents);
    public BuildingManager CreateBuildingManager(byte civId, Color civColor, LocalCivilizationEvents localEvents,
        ITaskSubmitter taskSubmitter, BuildingContext buildingContext, BuildingVisualThemeSO buildingVisualThemeSO)
    {
        return new BuildingManager(
            new BuildingRegistry(defaultBuildingsList, localEvents),
            territoryVisualizer,
            civId,
            gridSystem,
            civColor,
            localEvents,
            taskSubmitter,
            buildingContext,
            buildingVisualThemeSO
            );
    }
}