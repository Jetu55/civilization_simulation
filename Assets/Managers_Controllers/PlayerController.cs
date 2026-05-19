using UnityEngine;
using System;

public class PlayerController : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] Transform selectionHighlightPrefab;

    [Header("References")]
    [SerializeField] PlayerActions playerActions;

    PlayerGridInteraction playerInteraction;
    CameraMover camMover;
    WorldController worldController;
    Transform selectionHighlight;
    [SerializeField] SelectionUIController selectionUIController;

    ILogger logger;

    //Called by GameManager in Awake
    public void Init(ILogger logger, WorldController worldController, ControlsSettings settings) //Basically awake
    {
        if (worldController == null) throw new ArgumentNullException(nameof(PlayerController.worldController));
        if (logger == null) throw new ArgumentNullException(nameof(logger));
        if (settings == null) throw new ArgumentNullException(nameof(settings));
        this.logger = logger;
        this.worldController = worldController;

        selectionHighlight = Instantiate(selectionHighlightPrefab);
        selectionHighlight.localScale *= worldController.GridSize;

        playerInteraction = new PlayerGridInteraction(worldController.GridSystem, logger, worldController.GridSize, selectionHighlight, selectionUIController);

        camMover = new CameraMover(logger, Camera.main, settings);

        playerActions.Init(playerInteraction, camMover);
    }
}
