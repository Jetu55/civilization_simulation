using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public readonly struct CivilizationHistoryEntry
{
    public readonly HistoryType Type;
    public readonly string Description;

    public CivilizationHistoryEntry(HistoryType type, string desc)
    {
        Description = desc;
        Type = type;
    }
}