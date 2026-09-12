using UnityEngine;
using System;

public class PlayerController : ValidatedMonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] Transform selectionHighlightPrefab;

    [Header("References")]
    [Inject] PlayerActions playerActions;

    PlayerGridInteraction playerInteraction;
    CameraMover camMover;
    WorldController worldController;
    Transform selectionHighlight;
    [SerializeField] SelectionUIController selectionUIController;

    [Inject] ILogger logger;
    [Inject] GameEvents gameEvents;

    //Called by GameManager in Awake
    public void Init(WorldController worldController, ControlsSettings settings) //Basically awake
    {
        if (worldController == null) throw new ArgumentNullException(nameof(PlayerController.worldController));
        if (settings == null) throw new ArgumentNullException(nameof(settings));
        if(gameEvents == null) throw new ArgumentNullException(nameof(gameEvents));
        this.worldController = worldController;

        selectionHighlight = Instantiate(selectionHighlightPrefab);
        selectionHighlight.localScale *= worldController.GridSize;

        playerInteraction = new PlayerGridInteraction(worldController.GridSystem, logger, worldController.GridSize, selectionHighlight, selectionUIController);

        camMover = new CameraMover(Camera.main, settings, gameEvents, worldController.GridSystem.Width, worldController.GridSystem.Height);

        playerActions.Init(playerInteraction, camMover);
    }
}
