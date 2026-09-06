using System;
using System.Collections.Generic;
using UnityEngine;

public class ResourceChunk : IDisposable
{
    public Bounds Bounds { get; }
    private readonly GameEvents gameEvents;
    private readonly Dictionary<MeshRenderer, ResourceGroupRenderer> lod1RenderGroups = new Dictionary<MeshRenderer, ResourceGroupRenderer>();
    private readonly Dictionary<MeshRenderer, ResourceGroupRenderer> lod2RenderGroups = new Dictionary<MeshRenderer, ResourceGroupRenderer>();
    private readonly Dictionary<MeshRenderer, ResourceGroupRenderer> lod3RenderGroups = new Dictionary<MeshRenderer, ResourceGroupRenderer>();

    private Dictionary<MeshRenderer, ResourceGroupRenderer> activeRenderGroup;


    public ResourceChunk(Vector3 center, Vector3 size, CameraPosition camPos, GameEvents gameEvents)
    {
        Bounds = new Bounds(center, size);
        this.gameEvents = gameEvents;
        gameEvents.CameraHeightChanged += ApplyRenderGroup;

        ApplyRenderGroup(camPos);
    }

    public int AddInstance(PrefabLODGroup lodGroup, IGridEntity entity, Matrix4x4 matrix)
    {
        if (lodGroup.LOD1 == null)
        {
            Debug.LogError($"[ResourceChunk] Érvénytelen PrefabLODGroup az entitáshoz: {entity}");
            return -1;
        }

        GetOrCreateGroup(lod1RenderGroups, lodGroup.LOD1);
        GetOrCreateGroup(lod2RenderGroups, lodGroup.LOD2);
        GetOrCreateGroup(lod3RenderGroups, lodGroup.LOD3);

        lod1RenderGroups[lodGroup.LOD1].AddInstance(entity, matrix);
        lod2RenderGroups[lodGroup.LOD2].AddInstance(entity, matrix);
        return lod3RenderGroups[lodGroup.LOD3].AddInstance(entity, matrix);
    }

    public IGridEntity RemoveInstance(PrefabLODGroup lodGroup, int index)
    {
        if (lod1RenderGroups.TryGetValue(lodGroup.LOD1, out ResourceGroupRenderer g1))
        {
            g1.RemoveInstanceAt(index);
            lod2RenderGroups[lodGroup.LOD2].RemoveInstanceAt(index);
            return lod3RenderGroups[lodGroup.LOD3].RemoveInstanceAt(index);
        }
        return null;
    }

    public void Draw()
    {
        foreach (var group in activeRenderGroup.Values)
        {
            if (group.Count > 0)
            {
                group.Draw(Bounds);
            }
        }
    }

    public void Dispose()
    {
        DisposeDictionary(lod1RenderGroups);
        DisposeDictionary(lod2RenderGroups);
        DisposeDictionary(lod3RenderGroups);
        activeRenderGroup = null;
        gameEvents.CameraHeightChanged -= ApplyRenderGroup;
    }

    private ResourceGroupRenderer GetOrCreateGroup(Dictionary<MeshRenderer, ResourceGroupRenderer> dict, MeshRenderer renderer)
    {
        if (!dict.TryGetValue(renderer, out ResourceGroupRenderer group))
        {
            group = new ResourceGroupRenderer(renderer);
            dict[renderer] = group;
        }
        return group;
    }

    private void DisposeDictionary(Dictionary<MeshRenderer, ResourceGroupRenderer> dict)
    {
        foreach (var group in dict.Values)
        {
            group.Dispose();
        }
        dict.Clear();
    }

    void ApplyRenderGroup(CameraPosition camPos)
    {
        activeRenderGroup = camPos switch
        {
            CameraPosition.CLOSE => lod1RenderGroups,
            CameraPosition.MEDIUM => lod2RenderGroups,
            _ => lod3RenderGroups,
        };
    }
}