public class ByteIDProvider
{
    readonly bool[] idTable = new bool[256];

    public bool TryGetID(out byte ID)
    {
        for (int i = 0; i < 256; i++)
        {
            if (!idTable[i])
            {
                idTable[i] = true;
                ID = (byte)i;
                return true;
            }
        }
        ID = 0;
        return false;
    }

    public void RemoveID(byte ID)
    {
        idTable[ID] = false;
    }
}

public class IntIDProvider
{
    private bool[] idTable = new bool[256];
    public bool TryGetID(out int ID)
    {
        using (PerformanceLogger.Sample("IntIDProvider.TryGetID"))
        {
            for (int i = 0; i < idTable.Length; i++)
            {
                if (!idTable[i])
                {
                    idTable[i] = true;
                    ID = i;
                    return true;
                }
            }

            if (idTable.Length >= int.MaxValue / 2)
            {
                ID = 0;
                return false;
            }

            bool[] newTable = new bool[idTable.Length * 2];
            for (int i = 0; i < idTable.Length; i++)
            {
                newTable[i] = idTable[i];
            }
            ID = idTable.Length;
            idTable = newTable;
            return true;
        }
    }

    public void RemoveID(int ID)
    {
        if (ID >= idTable.Length || ID < 0) return;
        idTable[ID] = false;
    }
}
