using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiplomacyHistory
{
    public List<DiplomacyHistoryEntry> HistoryEntries { get; } = new List<DiplomacyHistoryEntry>();
    public Dictionary<HistoryType, DiplomacyHistoryEntry> HistoryEntriesDict { get; } = new Dictionary<HistoryType, DiplomacyHistoryEntry>();

    public void AddHistoryEntry(HistoryType type, string desc)
    {
        DiplomacyHistoryEntry entry = new DiplomacyHistoryEntry(type, desc);
        HistoryEntries.Add(entry);
        HistoryEntriesDict[type] = entry;
    }
}
