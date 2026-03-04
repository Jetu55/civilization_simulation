using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CustomRandom
{
    public List<int> valueList;

    public CustomRandom(List<int> valueList)
    {
        this.valueList = valueList;
    }

    public int GetRandom()
    {
        int sum = valueList.Sum();
        int random = Random.Range(0, sum);
        int currentSum = 0;
        for (int i = 0; i < valueList.Count; i++)
        {
            currentSum += valueList[i];
            if (random < currentSum) return i;
        }
        Debug.LogError("This is not possible");
        return 0;
    }
}
