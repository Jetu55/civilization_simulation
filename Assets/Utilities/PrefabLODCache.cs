using System;
using System.Collections.Generic;
using UnityEngine;

public static class PrefabLODCache
{
    static Dictionary<GameObject, PrefabLODGroup> cache = new();

    public static PrefabLODGroup Get(GameObject go)
    {
        if(!cache.TryGetValue(go, out PrefabLODGroup lodGroup))
        {
            lodGroup = CreateLODGroup(go);
            cache[go] = lodGroup;
        }
        
        return lodGroup;
    }

    static PrefabLODGroup CreateLODGroup(GameObject go)
    {
        LODGroup group = go.GetComponent<LODGroup>();

        if (group == null)
        {
            return new PrefabLODGroup(go.GetComponentInChildren<MeshRenderer>());
        }

        LOD[] lods = group.GetLODs();

        return lods.Length switch
        {
            1 => new PrefabLODGroup(lods[0].renderers[0] as MeshRenderer),

            2 => new PrefabLODGroup(
                lods[0].renderers[0] as MeshRenderer,
                lods[1].renderers[0] as MeshRenderer),

            3 => new PrefabLODGroup(
                lods[0].renderers[0] as MeshRenderer,
                lods[1].renderers[0] as MeshRenderer,
                lods[2].renderers[0] as MeshRenderer),

            _ => throw new ArgumentException($"[PrefabLODCache] {go.name} has an unsupported number of LOD levels: {lods.Length}")
        };
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCache()
    {
        cache.Clear();
    }
}
