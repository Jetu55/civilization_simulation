using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameSettings", menuName = "Settings/GameSettings")]
public class GameSettings : ScriptableObject
{
    [SerializeField] ControlsSettings controlsSettings;
    [SerializeField] VisualSettings visualSettings;
    public ControlsSettings ControlsSettings => controlsSettings;
    public VisualSettings VisualSettings => visualSettings;
}
