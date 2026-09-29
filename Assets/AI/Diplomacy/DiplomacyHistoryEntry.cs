using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public readonly struct DiplomacyHistoryEntry
{
    public readonly HistoryType Type;
    public readonly string Description;

    public DiplomacyHistoryEntry(HistoryType type, string desc)
    {
        Description = desc;
        Type = type;
    }
}