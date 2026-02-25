using UnityEngine;

public class GameManager : MonoBehaviour
{
    ILogger logger;
    [Header("Controller References")]
    [SerializeField] WorldController worldController;
    [SerializeField] PlayerController playerController;

    [Header("References")]
    [SerializeField] SettingsSO settings;

    void Awake()
    {
        GridEvents gridEvents = new GridEvents();
        GridEntityRegistry registry = new GridEntityRegistry(gridEvents);
        logger = new Logger();
        worldController.Init(logger, gridEvents);
        playerController.Init(logger, worldController, settings);
    }
}
