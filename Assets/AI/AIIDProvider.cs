using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIIDProvider
{
    private bool[] idTable = new bool[256];

    //If returns with 0 then no more IDs are available. Id 0 is for neutral civilization
    public byte GetID()
    {
        for (int i = 0; i < idTable.Length; i++)
        {
            if (!idTable[i])
            {
                idTable[i] = true;
                return (byte)i;
            }
        }
        return 0;
    }
}
