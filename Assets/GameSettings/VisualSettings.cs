using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "VisualSettings", menuName = "Settings/VisualSettings")]
public class VisualSettings : ScriptableObject
{
    [SerializeField] float sunUpdateInterval;
    public float SunUpdateInterval => sunUpdateInterval;

    [SerializeField] FPS sunShadowUpdateFrequency;
    public float SunShadowUpdateTime => 1.0f / (int)sunShadowUpdateFrequency;

    //factory pattern
}
