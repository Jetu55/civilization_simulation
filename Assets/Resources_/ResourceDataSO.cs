using System;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(fileName = "ResourceData", menuName = "Resource/ResourceData")]
public class ResourceDataSO : ScriptableObject
{
    [SerializeField] GameObject[] prefabVariations;
    [SerializeField] Sprite icon;

    [SerializeField] string resourceName;
    [SerializeField] ResourceGroup resourceGroup;
    [SerializeField] float amountPerGather; //how much resource is gathered per action

    [SerializeField] int minAmount; //the minimum amount of resource that can be generated
    [SerializeField] int maxAmount; //the maximum amount of resource that can be generated

    public string ResourceName => resourceName;
    public Sprite Icon => icon;
    public ResourceGroup ResourceGroup => resourceGroup;
    public float AmountPerGather => amountPerGather;
    public int MinAmount => minAmount;
    public int MaxAmount => maxAmount;
    public PrefabLODGroup LodGroup
    {
        get
        {
            if (prefabVariations == null || prefabVariations.Length == 0) throw new InvalidOperationException($"[ResourceDataSO] There is no prefab variation: {name}");

            return PrefabLODCache.Get(prefabVariations[Random.Range(0, prefabVariations.Length)]);
        }
    }

}
