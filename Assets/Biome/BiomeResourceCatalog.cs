using System.Collections.Generic;
using UnityEngine;

public class BiomeResourceCatalog
{
    public IReadOnlyList<BiomeDataSO> AllBiomes { get; }
    public IReadOnlyList<ResourceDataSO> AllResources { get; }

    readonly Dictionary<ResourceDataSO, HashSet<BiomeDataSO>> resourceToBiomes = new();
    readonly Dictionary<ResourceGroup, List<ResourceDataSO>> resourcesPerGroups = new();

    public BiomeResourceCatalog(List<BiomeDataSO> biomes)
    {
        AllBiomes = biomes;
        HashSet<ResourceDataSO> uniqueResources = new();

        foreach (BiomeDataSO biome in biomes)
        {
            if (biome.SpawnableResources == null) continue;

            foreach (ResourceSpawns spawn in biome.SpawnableResources)
            {
                if (spawn.Resource == null)
                {
                    Debug.LogError("[BiomeResourceCatalog] Resource is null");
                    continue;
                }

                uniqueResources.Add(spawn.Resource);

                if (!resourceToBiomes.TryGetValue(spawn.Resource, out var allowedBiomes))
                {
                    allowedBiomes = new HashSet<BiomeDataSO>();
                    resourceToBiomes[spawn.Resource] = allowedBiomes;
                }
                allowedBiomes.Add(biome);
            }
        }

        AllResources = new List<ResourceDataSO>(uniqueResources);

        foreach(ResourceDataSO so in AllResources)
        {
            if(!resourcesPerGroups.TryGetValue(so.ResourceGroup, out var value))
            {
                value = new List<ResourceDataSO>();
                resourcesPerGroups.Add(so.ResourceGroup, value);
            }
            value.Add(so);
        }
    }

    public bool IsResourceAllowedOnBiome(ResourceDataSO resource, BiomeDataSO biome)
    {
        return resourceToBiomes.TryGetValue(resource, out var biomes) && biomes.Contains(biome);
    }

    public IEnumerable<BiomeDataSO> GetValidBiomesFor(ResourceDataSO resource)
    {
        return resourceToBiomes.TryGetValue(resource, out var biomes) ? biomes : System.Array.Empty<BiomeDataSO>();
    }

    public IReadOnlyList<ResourceDataSO> GetAllResourcesInGroup(ResourceGroup group)
    {
        if(resourcesPerGroups.TryGetValue(group, out var value))
        {
            return value;
        }
        Debug.LogError("[BiomeResourceCatalog] Requested ResourceGroup not found in dict");
        return null;
    }
}