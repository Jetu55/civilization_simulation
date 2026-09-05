using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class ResourceGroupRenderer : IDisposable
{
    private readonly Mesh mesh;
    private readonly Material material;

    private readonly List<Matrix4x4> matrices = new List<Matrix4x4>(512);
    private readonly List<IGridEntity> entities = new List<IGridEntity>(512);

    private GraphicsBuffer matrixBuffer;
    private GraphicsBuffer argsBuffer;

    private readonly uint[] args = new uint[5] { 0, 0, 0, 0, 0 };
    private static readonly int MatrixBufferShaderId = Shader.PropertyToID("_MatrixBuffer");

    private bool isDirty = false;
    private int bufferCapacity = 0;

    public int Count => matrices.Count;

    public ResourceGroupRenderer(GameObject prefab)
    {
        MeshFilter meshFilter = prefab.GetComponentInChildren<MeshFilter>();
        MeshRenderer meshRenderer = prefab.GetComponentInChildren<MeshRenderer>();

        if (meshFilter == null || meshRenderer == null)
        {
            Debug.LogError($"[ResourceGroupRenderer] Hiányzó komponens: {prefab.name}");
            return;
        }

        mesh = meshFilter.sharedMesh;
        material = new Material(meshRenderer.sharedMaterial);

        argsBuffer = new GraphicsBuffer(GraphicsBuffer.Target.IndirectArguments, 1, 5 * sizeof(uint));
        args[0] = (mesh != null) ? (uint)mesh.GetIndexCount(0) : 0;
        args[1] = 0;
        args[2] = (mesh != null) ? (uint)mesh.GetIndexStart(0) : 0;
        args[3] = (mesh != null) ? (uint)mesh.GetBaseVertex(0) : 0;
        args[4] = 0;
        argsBuffer.SetData(args);
    }

    public int AddInstance(IGridEntity entity, Matrix4x4 matrix)
    {
        matrices.Add(matrix);
        entities.Add(entity);
        isDirty = true;
        return matrices.Count - 1;
    }

    public IGridEntity RemoveInstanceAt(int indexToRemove)
    {
        int lastIndex = matrices.Count - 1;
        if (indexToRemove < 0 || indexToRemove > lastIndex) return null;

        IGridEntity movedEntity = null;

        if (indexToRemove != lastIndex)
        {
            matrices[indexToRemove] = matrices[lastIndex];
            entities[indexToRemove] = entities[lastIndex];
            movedEntity = entities[indexToRemove];
        }

        matrices.RemoveAt(lastIndex);
        entities.RemoveAt(lastIndex);
        isDirty = true;

        return movedEntity;
    }

    // A Draw hívás most megkapja a Chunk saját Bounding Boxát
    public void Draw(Bounds chunkBounds)
    {
        if (mesh == null || material == null || matrices.Count == 0) return;

        if (isDirty)
        {
            UpdateGPUData();
            isDirty = false;
        }

        // A Unity a chunkBounds alapján végzi el a Frustum és Shadow cullingot!
        Graphics.DrawMeshInstancedIndirect(
            mesh,
            0,
            material,
            chunkBounds,
            argsBuffer,
            0,
            null,
            ShadowCastingMode.On
        );
    }

    private void UpdateGPUData()
    {
        int count = matrices.Count;

        if (matrixBuffer == null || count > bufferCapacity)
        {
            bufferCapacity = Mathf.Max(Mathf.NextPowerOfTwo(count), 64);
            matrixBuffer?.Release();
            matrixBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, bufferCapacity, 64);
            material.SetBuffer(MatrixBufferShaderId, matrixBuffer);
        }

        if (count > 0)
        {
            matrixBuffer.SetData(matrices, 0, 0, count);
        }

        args[1] = (uint)count;
        argsBuffer.SetData(args);
    }

    public void Dispose()
    {
        matrixBuffer?.Release();
        matrixBuffer = null;

        argsBuffer?.Release();
        argsBuffer = null;

        if (material != null)
        {
            UnityEngine.Object.Destroy(material);
        }
    }
}