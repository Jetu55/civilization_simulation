using UnityEngine;

public class PlayerController : ValidatedMonoBehaviour
{
    [Header("References")]
    [Inject] PlayerActions playerActions;
    [Inject] ILogger logger;
    [Inject] GameEvents gameEvents;
    CameraMover camMover;

    //Called by GameManager in Awake
    public void Init(WorldController worldController, ControlsSettings settings, PlayerGridInteraction playerGridInteraction) //Basically awake
    {
        camMover = new CameraMover(Camera.main, settings, gameEvents, worldController.GridSystem.Width, worldController.GridSystem.Height);

        playerActions.Init(playerGridInteraction, camMover);
    }
}
