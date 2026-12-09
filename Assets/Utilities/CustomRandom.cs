using System.Collections.Generic;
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
        int sum = 0;
        foreach(var item in valueList)
        {
            sum += item;
        }
        int random = Random.Range(0, sum);
        int currentSum = 0;
        for (int i = 0; i < valueList.Count; i++)
        {
            currentSum += valueList[i];
            if (random < currentSum) return i;
        }
        Debug.LogError("[CustomRandom] This is not possible");
        return 0;
    }
}
