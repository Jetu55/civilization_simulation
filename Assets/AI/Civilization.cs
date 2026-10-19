using System;
using System.Collections.Generic;

public class Civilization : IDisposable
{
    public string Name { get;}
    public CivilizationData Data { get; }
    public CitizenManager CitizenManager { get; }
    public BuildingManager BuildingManager { get; }
    public ResourceManager ResourceManager { get; }
    readonly CivilizationDirector Director;
    public WorkplaceManager WorkplaceManager { get; }
    public RelationManager RelationManager { get; }
    public MilitaryManager MilitaryManager { get; }

    public CivilizationCombinedBonus CivCombinedBonus { get; }
    public CivilizationStatManager CivStatManager { get; }
    public CitizenResearchBonusProvider CitizenResearchBonuses { get; }
    public CivilizationResearchBonusProvider CivResearchBonuses { get; }
    public CivilizationBuildingBonusProvider CivBuildingBonusProvider { get; }
    public GlobalCivilizationEvents GlobalEvents { get; }

    readonly List<TimedAction> routineActions = new List<TimedAction>();

    public Civilization(CivilizationData data, CitizenManager citizenManager, BuildingManager buildingManager,
        ResourceManager resourceManager, CivilizationDirector director,
        WorkplaceManager workplaceManager, RelationManager relationManager, CivilizationCombinedBonus civCombinedBonus,
        CivilizationStatManager civStatManager, CitizenResearchBonusProvider citizenResearchBonuses,
        CivilizationResearchBonusProvider civResearchBonuses, CivilizationBuildingBonusProvider civBuildingBonusProvider,
        GlobalCivilizationEvents globalEvents, List<TimedAction> routineActions, MilitaryManager militaryManager)
    {
        Data = data;
        CitizenManager = citizenManager;
        BuildingManager = buildingManager;
        ResourceManager = resourceManager;
        Director = director;
        WorkplaceManager = workplaceManager;
        RelationManager = relationManager;
        MilitaryManager = militaryManager;

        CivCombinedBonus = civCombinedBonus;
        CivStatManager = civStatManager;
        CitizenResearchBonuses = citizenResearchBonuses;
        CivResearchBonuses = civResearchBonuses;
        CivBuildingBonusProvider = civBuildingBonusProvider;

        GlobalEvents = globalEvents;

        this.routineActions = routineActions;

        Name = $"Civ - No.{Data.ID}";
    }

    public void UpdateCivilization()
    {
        Director.RunMonitors();
        CivStatManager.UpdateStats();
        for(int i = 0; i < routineActions.Count; i++)
        {
            routineActions[i].Run();
        }
    }

    public void Dispose()
    {
        BuildingManager.Dispose();
        ResourceManager.Dispose();
        Director.Dispose();
        CitizenResearchBonuses.Dispose();
        CivResearchBonuses.Dispose();
        CivBuildingBonusProvider.Dispose();
        CivCombinedBonus.Dispose();
        WorkplaceManager.Dispose();
        RelationManager.Dispose();
        MilitaryManager.Dispose();

        //TODO Ezt majd a globális kezeléshez kell adni nem helyileg
        GlobalEvents.InvokeCivilizationDisposed(Data.ID);
    }
}
