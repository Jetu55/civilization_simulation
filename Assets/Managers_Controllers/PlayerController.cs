using UnityEngine;
using System;

public class PlayerController : MonoBehaviour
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

    //Called by GameManager in Awake
    public void Init(WorldController worldController, ControlsSettings settings) //Basically awake
    {
        if (worldController == null) throw new ArgumentNullException(nameof(PlayerController.worldController));
        if (settings == null) throw new ArgumentNullException(nameof(settings));
        this.worldController = worldController;

        selectionHighlight = Instantiate(selectionHighlightPrefab);
        selectionHighlight.localScale *= worldController.GridSize;

        playerInteraction = new PlayerGridInteraction(worldController.GridSystem, logger, worldController.GridSize, selectionHighlight, selectionUIController);

        camMover = new CameraMover(logger, Camera.main, settings);

        playerActions.Init(playerInteraction, camMover);
    }
}
