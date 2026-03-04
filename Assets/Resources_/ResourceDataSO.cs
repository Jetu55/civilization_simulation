using UnityEngine;
using Random = UnityEngine.Random;
using System;

[CreateAssetMenu(fileName = "ResourceData", menuName = "Resource/ResourceData")]
public class ResourceDataSO : ScriptableObject
{
    [SerializeField] GameObject[] prefabVariations;

    [SerializeField] string resourceName;
    [SerializeField] ResourceGroup resourceGroup;
    [SerializeField] float amountPerGather; //how much resource is gathered per action

    [SerializeField] int minAmount; //the minimum amount of resource that can be generated
    [SerializeField] int maxAmount; //the maximum amount of resource that can be generated

    public GameObject GetPrefab()
    {
        if (prefabVariations == null || prefabVariations.Length == 0) throw new ArgumentException(nameof(prefabVariations) + " it is null or empty");

        return prefabVariations[Random.Range(0, prefabVariations.Length)];
    }
    public string ResourceName => resourceName;
    public ResourceGroup ResourceGroup => resourceGroup;
    public float AmountPerGather => amountPerGather;
    public int MinAmount => minAmount;
    public int MaxAmount => maxAmount;
}
