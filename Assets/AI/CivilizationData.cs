using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class CivilizationData
{
    public byte ID { get; private set; }
    public Color CivColor { get; private set; }
    public CitizenRaceSO RaceSO { get; private set; }

    public CivilizationData(Color civColor, byte Id, CitizenRaceSO raceSO)
    {
        ID = Id;
        CivColor = civColor;
        RaceSO = raceSO;
    }
}
