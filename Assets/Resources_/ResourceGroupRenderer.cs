using System.Collections.Generic;
using UnityEngine;

public class ResourceGroupRenderer
{
    Mesh mesh;
    Material material;

    List<Matrix4x4> matrixs = new List<Matrix4x4>();
    List<Matrix4x4[]> matrixBatches = new List<Matrix4x4[]>();
    bool isDirty = false;

    public ResourceGroupRenderer(GameObject prefab)
    {
        MeshFilter meshFilter = prefab.GetComponentInChildren<MeshFilter>();
        MeshRenderer meshRenderer = prefab.GetComponentInChildren<MeshRenderer>();

        if (meshFilter == null || meshRenderer == null)
        {
            Debug.LogError("Prefab must have a MeshFilter and MeshRenderer component.");
        }

        mesh = meshFilter.sharedMesh;
        material = meshRenderer.sharedMaterial;
    }

    public void AddInstance(Matrix4x4 matrix)
    {
        matrixs.Add(matrix);
        isDirty = true;
    }

    public void RemoveInstance(Matrix4x4 matrix)
    {
        matrixs.Remove(matrix);
        isDirty = true;
    }

    public void Draw()
    {
        if (mesh == null || material == null || matrixs.Count == 0) return;

        if (isDirty)
        {
            RebuildBatches();
            isDirty = false;
        }

        foreach (var batch in matrixBatches)
        {
            Graphics.DrawMeshInstanced(mesh, 0, material, batch, batch.Length);
        }
    }

    private void RebuildBatches()
    {
        matrixBatches.Clear();

        int totalInstances = matrixs.Count;
        int batchSize = 1023; // A Unity technikai limitje

        for (int i = 0; i < totalInstances; i += batchSize)
        {
            int currentBatchSize = Mathf.Min(batchSize, totalInstances - i);
            Matrix4x4[] batch = new Matrix4x4[currentBatchSize];

            // Átmásoljuk a megfelelő szeletet a listából a tömbbe
            matrixs.CopyTo(i, batch, 0, currentBatchSize);

            matrixBatches.Add(batch);
        }
    }
}
