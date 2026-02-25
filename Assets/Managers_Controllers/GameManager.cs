using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
        logger = new Logger();
        worldController.Init(logger);
        playerController.Init(logger, worldController, settings);
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
