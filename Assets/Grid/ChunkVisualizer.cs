using System.Collections.Generic;
using System;
using UnityEngine;
using Unity.Jobs;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ChunkVisualizer : MonoBehaviour
{
    private Mesh mesh;
    private Vector3[] vertices;
    private int[] triangles;
    private Color[] colors;

    GridSystem gridSystem;
    GridEvents gridEvents;
    int chunkWidth;
    int chunkHeight;
    float gridSize;

    int chunkStartPositionX;
    int chunkStartPositionZ;

    //majd subscription

    void OnDestroy()
    {

    }

    public void Init(GridSystem gridSystem, GridEvents gridEvents, int chunkWidth, int chunkHeight, float gridSize, int chunkStartPositionX, int chunkStartPositionZ)
    {
        if (gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));
        if (gridEvents == null) throw new ArgumentNullException(nameof(gridEvents));
        this.gridSystem = gridSystem;
        this.gridEvents = gridEvents;
        this.chunkWidth = chunkWidth;
        this.chunkHeight = chunkHeight;
        this.gridSize = gridSize;
        this.chunkStartPositionX = chunkStartPositionX;
        this.chunkStartPositionZ = chunkStartPositionZ;

        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;

        vertices = new Vector3[(chunkWidth + 1) * (chunkHeight + 1)];
        colors = new Color[(chunkWidth + 1) * (chunkHeight + 1)];
        triangles = new int[chunkWidth * chunkHeight * 6];

        GenerateMesh();
        //GenerateMeshMultiThread();
    }

    private void GenerateMesh()
    {
        //Vertices / Color
        for (int z = 0; z <= chunkHeight; z++)
        {
            for (int x = 0; x <= chunkWidth; x++)
            {
                vertices[z * (chunkWidth + 1) + x] = new Vector3(x * gridSize, 0, z * gridSize);

                int globalX = chunkStartPositionX + x;
                int globalZ = chunkStartPositionZ + z;
                colors[z * (chunkWidth + 1) + x] = GetBlendedColor(globalX, globalZ);
                //colors.Add(GetBlendedColor(globalX, globalZ));
            }
        }

        int triIndex = 0;
        //Triangles
        for (int z = 0; z < chunkHeight; z++)
        {
            for (int x = 0; x < chunkWidth; x++)
            {
                int currentVertice = CurrentVerticeIndex(x, z);
                int upperVertice = UpperVerticeIndex(x, z);
                int rightVertice = RightVerticeIndex(x, z);
                int upperRightVertice = UpperRightVerticeIndex(x, z);

                triangles[triIndex] = currentVertice;
                triangles[triIndex + 1] = upperVertice;
                triangles[triIndex + 2] = upperRightVertice;

                triangles[triIndex + 3] = currentVertice;
                triangles[triIndex + 4] = upperRightVertice;
                triangles[triIndex + 5] = rightVertice;
                triIndex += 6;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.colors = colors;
        mesh.RecalculateNormals();
    }

    //private void GenerateMeshMultiThread()
    //{

    //    int vertCount = (chunkHeight + 1) * (chunkWidth + 1);
    //    int triCount = chunkWidth * chunkHeight * 6;

    //    NativeArray<float3> vertices = new NativeArray<float3>(vertCount, Allocator.TempJob);
    //    NativeArray<int> triangles = new NativeArray<int>(triCount, Allocator.TempJob);

    //    GenerateVerticesJob vertexJob = new GenerateVerticesJob
    //    {
    //        chunkWidth = this.chunkWidth,
    //        gridSize = this.gridSize,
    //        vertices = vertices
    //    };

    //    GenerateTrianglesJob triangleJob = new GenerateTrianglesJob
    //    {
    //        chunkWidth = this.chunkWidth,
    //        chunkHeight = this.chunkHeight,
    //        triangles = triangles
    //    };

    //    JobHandle vertexHandle = vertexJob.ScheduleParallel(vertCount, 64, default);
    //    JobHandle triangleHandle = triangleJob.ScheduleParallel(chunkHeight, 1, vertexHandle);

    //    triangleHandle.Complete();

    //    Vector3[] meshVertices = new Vector3[vertCount];

    //    for (int i = 0; i < vertCount; i++)
    //    {
    //        meshVertices[i] = vertices[i];
    //        int x = i % (chunkWidth + 1);
    //        int z = i / (chunkWidth + 1);
    //        colors[i] = GetBlendedColor(chunkStartPositionX + x, chunkStartPositionZ + z);
    //    }

    //    mesh.vertices = meshVertices;
    //    mesh.triangles = triangles.ToArray();
    //    mesh.colors = colors;
    //    mesh.RecalculateNormals();

    //    vertices.Dispose();
    //    triangles.Dispose();
    //}

    private int CurrentVerticeIndex(int x, int z)
    {
        return x + z * (chunkWidth + 1);
    }

    private int UpperVerticeIndex(int x, int z)
    {
        return x + (z + 1) * (chunkWidth + 1);
    }

    private int RightVerticeIndex(int x, int z)
    {
        return (x + 1) + z * (chunkWidth + 1);
    }

    private int UpperRightVerticeIndex(int x, int z)
    {
        return (x + 1) + (z + 1) * (chunkWidth + 1);
    }

    private Color GetBlendedColor(int globalX, int globalZ)
    {
        Color blendedColor = Color.black;
        int validCells = 0;

        //bal also, jobb also, bal felso, jobb felso (sajat maga)
        int[] dx = { -1, 0, -1, 0 };
        int[] dz = { -1, -1, 0, 0 };

        for (int i = 0; i < 4; i++)
        {
            int cellX = globalX + dx[i];
            int cellZ = globalZ + dz[i];

            if (cellX >= 0 && cellX < gridSystem.Width && cellZ >= 0 && cellZ < gridSystem.Height)
            {
                blendedColor += gridSystem.GetNode(cellX, cellZ).BiomeData.Color;
                validCells++;
            }
        }

        return validCells > 0 ? blendedColor / validCells : Color.white;
    }

    private Color GetBlendedColorV2(int globalX, int globalZ)
    {
        List<Color> colors = new List<Color>();

        //bal also, jobb also, bal felso, jobb felso (sajat maga)
        int[] dx = { -1, 0, -1, 0 };
        int[] dz = { -1, -1, 0, 0 };

        for (int i = 0; i < 4; i++)
        {
            int cellX = globalX + dx[i];
            int cellZ = globalZ + dz[i];

            if (cellX >= 0 && cellX < gridSystem.Width && cellZ >= 0 && cellZ < gridSystem.Height)
            {
                if (!colors.Contains(gridSystem.GetNode(cellX, cellZ).BiomeData.Color)) colors.Add(gridSystem.GetNode(cellX, cellZ).BiomeData.Color);
            }
        }
        Color blendedColor = Color.black;
        for (int i = 0; i < colors.Count; i++)
        {
            blendedColor += colors[i];
        }

        return colors.Count > 0 ? blendedColor / colors.Count : Color.white;
    }

    [BurstCompile]
    struct GenerateVerticesJob : IJobFor
    {
        public int chunkWidth;
        public float gridSize;

        public NativeArray<float3> vertices;
        
        public void Execute(int index)
        {
            int x = index % (chunkWidth+1);
            int z = index / (chunkWidth+1);

            vertices[index] = new float3(x * gridSize, 0f, z * gridSize);
        }
    }

    [BurstCompile]
    struct GenerateTrianglesJob : IJobFor
    {
        public int chunkWidth;
        public int chunkHeight;

        [NativeDisableParallelForRestriction]
        public NativeArray<int> triangles;

        public void Execute(int z)
        {
            for (int x = 0; x < chunkWidth; x++)
            {
                int vertIndex = z * (chunkWidth + 1) + x;
                int triIndex = (z * chunkWidth + x) * 6;

                triangles[triIndex + 0] = vertIndex;
                triangles[triIndex + 1] = vertIndex + chunkWidth + 1;
                triangles[triIndex + 2] = vertIndex + 1;

                triangles[triIndex + 3] = vertIndex + 1;
                triangles[triIndex + 4] = vertIndex + chunkWidth + 1;
                triangles[triIndex + 5] = vertIndex + chunkWidth + 2;
            }
        }
    }

    /*
    Az igazi power akkor jön:

    Schedule Update()-ben

    Complete LateUpdate()-ben

    vagy következő frame-ben
     */
}
