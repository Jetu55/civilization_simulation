using System.Collections.Generic;
using UnityEngine;
using System;
using Random = UnityEngine.Random;

public class CivilizationManager : ValidatedMonoBehaviour, ICivilizationIdentifier
{
    [SerializeField] int initialPopulation;
    [Inject] TerritoryVisualizer territoryVisualizer;

    [SerializeField] List<BuildingDataSO> defaultBuildingsList;

    [SerializeField] int civilizationCount;

    [SerializeField] bool startWithMaxResources;

    readonly GlobalCivilizationEvents globalEvents = new GlobalCivilizationEvents();
    readonly ByteIDProvider idProvider = new ByteIDProvider();

    GridSystem gridSystem;
    [Inject] GridEvents gridEvents;
    [Inject] GameEvents gameEvents;
    SpatialEntityRegistry entityRegistry;
    IPathFinding pathFinding;
    [Inject] ILogger logger;
    Transform civParentHolder;
    List<CitizenRaceSO> citizenRaceList;

    BountyBoardService bountyBoardService;

    readonly Dictionary<byte, Civilization> civilizationDict = new();
    public IReadOnlyCollection<Civilization> Civilizations => civilizationDict.Values;

    CivilizationFactory factory;

    List<Civilization> civsToRemove = new List<Civilization>();

    public void Init(GridSystem gridSystem,
        SpatialEntityRegistry entityRegistry, IPathFinding pathFinding, Transform civParentHolder,
        List<CitizenRaceSO> citizenRaceList)
    {
        this.gridSystem = gridSystem ?? throw new ArgumentNullException(nameof(gridSystem));
        this.entityRegistry = entityRegistry ?? throw new ArgumentNullException(nameof(entityRegistry));
        this.pathFinding = pathFinding ?? throw new ArgumentNullException(nameof(pathFinding));
        this.civParentHolder = civParentHolder != null ? civParentHolder : throw new ArgumentNullException(nameof(civParentHolder));
        this.citizenRaceList = citizenRaceList ?? throw new ArgumentNullException(nameof(citizenRaceList));

        territoryVisualizer.Init(gridSystem);

        bountyBoardService = new BountyBoardService(this);

        factory = new CivilizationFactory(
            civilizationDict,
            defaultBuildingsList,
            globalEvents,
            entityRegistry,
            territoryVisualizer,
            gridSystem,
            gridEvents,
            pathFinding,
            logger,
            bountyBoardService,
            this,
            gameEvents
            );
    }

    private void Start()
    {
        //lefoglaljuk a neutrális ID-t, hogy a többi civ ne kaphassa meg
        idProvider.TryGetID(out byte _);

        ////TEST
        //TESTCreateCivilization(0);
        //TESTCreateCivilization(1);

        //return;
        ////TEST END
        for (int i = 0; i < civilizationCount; i++)
        {
            CreateCivilization();
        }
    }

    private void OnDestroy()
    {
        foreach (Civilization civ in Civilizations)
        {
            civ.Dispose();
        }
    }

    void Update()
    {
        foreach(Civilization civ in Civilizations)
        {
            if (!civ.IsValid) continue;
            using (PerformanceLogger.Sample("CivilizationManager.Citizen.Update")) civ.CitizenManager.UpdateCitizens();

            using (PerformanceLogger.Sample("CivilizationManager.Civilization.Update")) civ.UpdateCivilization();
        }
        using (PerformanceLogger.Sample("CivilizationManager.BountyService.Run")) bountyBoardService.Run();

        foreach(Civilization civ in civsToRemove)
        {
            DisposeCiv(civ);
        }
        civsToRemove.Clear();
    }

    public Civilization GetCivilization(byte civId)
    {
        if (civilizationDict.TryGetValue(civId, out Civilization civ)) return civ;
        return null;
    }

    public bool TryPlaceCivilization(Vector2Int pos, CitizenRaceSO race, out Civilization civ)
    {
        if (!idProvider.TryGetID(out byte ID))
        {
            Debug.LogWarning("Maximum number of civilizations reached, no more IDs available.");
            civ = null;
            return false;
        }

        if (!factory.TryCreateCivilization(ID, race, initialPopulation, startWithMaxResources, pos, out civ))
        {
            idProvider.RemoveID(ID);
            civ = null;
            return false;
        }

        civ.CivilizationDestroyed += OnCivilizationDestroyed;
        return true;
    }

    private void CreateCivilization()
    {
        if(!idProvider.TryGetID(out byte ID))
        {
            Debug.LogWarning("Maximum number of civilizations reached, no more IDs available.");
            return;
        }
        int randomIndex = Random.Range(0, citizenRaceList.Count);

        if(!factory.TryCreateCivilization(ID, citizenRaceList[randomIndex], initialPopulation, startWithMaxResources, out Civilization civ))
        {
            idProvider.RemoveID(ID);
            return;
        }

        civ.CivilizationDestroyed += OnCivilizationDestroyed;
    }

    void OnCivilizationDestroyed(Civilization civ)
    {
        civsToRemove.Add(civ);
    }

    void DisposeCiv(Civilization civ)
    {
        byte id = civ.Data.ID;
        globalEvents.InvokeCivilizationDisposed(id);
        civilizationDict.Remove(id);
        civ.Dispose();
        idProvider.RemoveID(id);
    }

    private void TESTCreateCivilization(int raceIndex)
    {
        if (!idProvider.TryGetID(out byte ID))
        {
            Debug.LogWarning("Maximum number of civilizations reached, no more IDs available.");
            return;
        }

        if (!factory.TryCreateCivilization(ID, citizenRaceList[raceIndex], initialPopulation, startWithMaxResources, out Civilization civ))
        {
            idProvider.RemoveID(ID);
        }
        civ.CivilizationDestroyed += OnCivilizationDestroyed;
    }

    [ContextMenu("Print 1. Civs RM Log")]
    private void TESTPrintRMLog()
    {
        //Collection miatt nem lehet csak így megkapni az 1.-t
        foreach (Civilization civ in Civilizations)
        {
            civ.ResourceManager.TESTLog();
            break;
        }
        
    }

    [ContextMenu("Print 1. Civs 1. Citizen Stats")]
    private void TESTPrintCitizenLog()
    {
        //Collection miatt nem lehet csak így megkapni az 1.-t
        foreach (Civilization civ in Civilizations)
        {
            civ.CitizenManager.Citizens[0].WriteCitizenStats();
            break;
        }
    }
}
