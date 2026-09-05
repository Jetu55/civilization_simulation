using System;
using System.Collections.Generic;
using UnityEngine;

public class ResourceChunk : IDisposable
{
    public Bounds Bounds { get; }
    private readonly Dictionary<GameObject, ResourceGroupRenderer> renderGroups = new Dictionary<GameObject, ResourceGroupRenderer>();

    public ResourceChunk(Vector3 center, Vector3 size)
    {
        Bounds = new Bounds(center, size);
    }

    public int AddInstance(GameObject prefab, IGridEntity entity, Matrix4x4 matrix)
    {
        if (!renderGroups.TryGetValue(prefab, out ResourceGroupRenderer group))
        {
            group = new ResourceGroupRenderer(prefab);
            renderGroups[prefab] = group;
        }

        return group.AddInstance(entity, matrix);
    }

    public IGridEntity RemoveInstance(GameObject prefab, int index)
    {
        if (renderGroups.TryGetValue(prefab, out ResourceGroupRenderer group))
        {
            return group.RemoveInstanceAt(index);
        }
        return null;
    }

    public void Draw()
    {
        foreach (var group in renderGroups.Values)
        {
            if (group.Count > 0)
            {
                group.Draw(Bounds);
            }
        }
    }

    public void Dispose()
    {
        foreach (var group in renderGroups.Values)
        {
            group.Dispose();
        }
        renderGroups.Clear();
    }
}