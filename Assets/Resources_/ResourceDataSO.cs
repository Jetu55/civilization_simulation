using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ResourceData", menuName = "Resource/ResourceData")]
public class ResourceDataSO : ScriptableObject
{
    [SerializeField] string resourceName;
    [SerializeField] ResourceGroup resourceGroup;
    [SerializeField] float amountPerGather; //how much resource is gathered per action

    [SerializeField] int minAmount; //the minimum amount of resource that can be generated
    [SerializeField] int maxAmount; //the maximum amount of resource that can be generated

    [SerializeField] List<BiomeDataSO> allowedBiomes;

    public string ResourceName => resourceName;
    public ResourceGroup ResourceGroup => resourceGroup;
    public float AmountPerGather => amountPerGather;
    public int MinAmount => minAmount;
    public int MaxAmount => maxAmount;
    public List<BiomeDataSO> AllowedBiomes => allowedBiomes;
}
