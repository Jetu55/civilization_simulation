using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingContext
{
    public LocalCivilizationEvents LocalEvents { get; private set; }

    public BuildingContext(LocalCivilizationEvents localEvents)
    {
        LocalEvents = localEvents;
    }
}
