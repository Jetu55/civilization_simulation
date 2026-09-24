using System.Collections.Generic;
using System;

public class CivilizationFactory
{
    readonly List<Civilization> civList;
    readonly List<BuildingDataSO> defaultBuildingsList;
    readonly GlobalCivilizationEvents globalEvents;
    readonly SpatialEntityRegistry entityRegistry;

    public CivilizationFactory(List<Civilization> civList, List<BuildingDataSO> defaultBuildingsList, GlobalCivilizationEvents globalEvents, SpatialEntityRegistry entityRegistry)
    {
        this.civList = civList ?? throw new ArgumentNullException(nameof(civList));
        this.defaultBuildingsList = defaultBuildingsList ?? throw new ArgumentNullException(nameof(defaultBuildingsList));
        this.globalEvents = globalEvents ?? throw new ArgumentNullException(nameof(globalEvents));
        this.entityRegistry = entityRegistry ?? throw new ArgumentNullException(nameof(entityRegistry));
    }

    public SpatialEntityRegistry CreateSpatialEntityRegistry() => entityRegistry;
    public GlobalCivilizationEvents CreateGlobalCivilizationEvents() => globalEvents;

    public RelationManager CreateRelationManager(CitizenRaceSO race, LocalCivilizationEvents localEvents) => new RelationManager(civList, race, globalEvents, localEvents);
}