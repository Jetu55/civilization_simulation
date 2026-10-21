using UnityEngine;
using System;

public class PlayerController : ValidatedMonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] Transform selectionHighlightPrefab;

    [Header("References")]
    [Inject] PlayerActions playerActions;
    [Inject] ILogger logger;
    [Inject] GameEvents gameEvents;
    [Inject] CivilizationManager civManager;
    [Inject] GameUIController gameUIController;

    public PlayerGridInteraction PlayerGridInteraction { get; private set; }
    CameraMover camMover;
    Transform selectionHighlight;

    //Called by GameManager in Awake
    public void Init(WorldController worldController, ControlsSettings settings) //Basically awake
    {
        selectionHighlight = Instantiate(selectionHighlightPrefab);
        selectionHighlight.localScale *= worldController.GridSize;

        InspectTool defaultTool = new InspectTool(gameUIController.InspectPanel, civManager, selectionHighlight);
        PlayerGridInteraction = new PlayerGridInteraction(worldController.GridSystem, logger, defaultTool);

        camMover = new CameraMover(Camera.main, settings, gameEvents, worldController.GridSystem.Width, worldController.GridSystem.Height);

        playerActions.Init(PlayerGridInteraction, camMover, gameUIController.InputBlocker);
    }
}
