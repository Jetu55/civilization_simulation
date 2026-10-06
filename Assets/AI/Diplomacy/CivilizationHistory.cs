using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class CivilizationHistory
{
    public List<CivilizationHistoryEntry> HistoryEntries { get; } = new List<CivilizationHistoryEntry>();
    public ICivilizationIdentifier civIdentifier;

    void SaveHistoryEntry(HistoryType type, string desc)
    {
        CivilizationHistoryEntry entry = new CivilizationHistoryEntry(type, desc);
        HistoryEntries.Add(entry);
    }

    public void CreateResourceTradeHistory()
    {
        SaveHistoryEntry(HistoryType.Economy, "The civilization put up a resource request.");
    }
}
