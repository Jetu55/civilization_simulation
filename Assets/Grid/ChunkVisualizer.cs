using System;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ChunkVisualizer : MonoBehaviour
{
    Mesh mesh;
    Color[] colors;
    GridSystem gridSystem;
    GridEvents gridEvents;
    int chunkWidth;
    int chunkHeight;

    int chunkStartPositionX;
    int chunkStartPositionZ;

    //majd subscription

    void OnDestroy()
    {
        gridEvents.OnGridChanged -= OnGridNodeDataChanged;
    }

    public void Init(GridSystem gridSystem, GridEvents gridEvents, int chunkWidth, int chunkHeight, float gridSize, int chunkStartPositionX, int chunkStartPositionZ, float[] heightMap)
    {
        if (gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));
        if (gridEvents == null) throw new ArgumentNullException(nameof(gridEvents));
        this.gridSystem = gridSystem;
        this.gridEvents = gridEvents;
        this.chunkWidth = chunkWidth;
        this.chunkHeight = chunkHeight;
        this.chunkStartPositionX = chunkStartPositionX;
        this.chunkStartPositionZ = chunkStartPositionZ;

        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;

        Vector3[] vertices = new Vector3[(chunkWidth + 1) * (chunkHeight + 1)];
        colors = new Color[(chunkWidth + 1) * (chunkHeight + 1)];
        int[] triangles = new int[chunkWidth * chunkHeight * 6];

        GenerateMesh(vertices, colors, triangles, mesh, heightMap);
        gridEvents.OnGridChanged += OnGridNodeDataChanged;
    }

    private void GenerateMesh(Vector3[] vertices, Color[] colors, int[] triangles, Mesh mesh, float[] heightMap = null)
    {
        //Vertices / Color
        for (int z = 0; z <= chunkHeight; z++)
        {
            for (int x = 0; x <= chunkWidth; x++)
            {
                int globalX = chunkStartPositionX + x;
                int globalZ = chunkStartPositionZ + z;
                float randomY = Random.Range(-0.06f, 0.04f);
                if (heightMap != null) vertices[z * (chunkWidth + 1) + x] = new Vector3(x, heightMap[globalX + (gridSystem.Width + 1) * globalZ], z);
                else vertices[z * (chunkWidth + 1) + x] = new Vector3(x, randomY, z);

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
                blendedColor += gridSystem.GetBiomeData(cellX, cellZ).Color;
                validCells++;
            }
        }

        return validCells > 0 ? blendedColor / validCells : Color.white;
    }

    void OnGridNodeDataChanged(int globalX, int globalZ, GridNodeData node)
    {
        int localX = globalX - chunkStartPositionX;
        int localZ = globalZ - chunkStartPositionZ;

        if (localX < -1 || localX >= chunkWidth || localZ < -1 || localZ >= chunkHeight) return;

        for (int dz = 0; dz <= 1; dz++)
        {
            for (int dx = 0; dx <= 1; dx++)
            {
                int vx = localX + dx;
                int vz = localZ + dz;

                if (vx >= 0 && vx <= chunkWidth && vz >= 0 && vz <= chunkHeight)
                {
                    int vertexIndex = vx + vz * (chunkWidth + 1);
                    colors[vertexIndex] = GetBlendedColor(globalX + dx, globalZ + dz);
                }
            }
        }

        mesh.colors = colors;
    }
}
