using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class ProceduralGridVisualizer : MonoBehaviour
{
    [Header("Render Settings")]
    [SerializeField] private Mesh tileMesh; // Egy sima 1x1-es Quad (vagy Cube) mesh
    [SerializeField] private Material proceduralMaterial; // Speciális shader material

    private ComputeBuffer cellDataBuffer;
    private Bounds renderBounds;

    // Struct, ami pontosan megegyezik a Shader által várt adatokkal
    [StructLayout(LayoutKind.Sequential)]
    private struct CellGPUData
    {
        public Vector3 Position;
        public Color Color;
    }

    public void Init(GridSystem gridSystem, List<BiomeDataSO> biomeList)
    {
        if (gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));

        int totalCells = gridSystem.Width * gridSystem.Height;

        // 1. Lefoglaljuk a GPU memóriát (1 CellGPUData = 12 byte (Vec3) + 16 byte (Color) = 28 byte)
        cellDataBuffer = new ComputeBuffer(totalCells, Marshal.SizeOf<CellGPUData>());

        // 2. Ideiglenes tömb az adatok előkészítéséhez
        CellGPUData[] gpuDataArray = new CellGPUData[totalCells];

        // 3. Adatok feltöltése és színkeverés (blending)
        for (int z = 0; z < gridSystem.Height; z++)
        {
            for (int x = 0; x < gridSystem.Width; x++)
            {
                int index = x + z * gridSystem.Width;

                gpuDataArray[index] = new CellGPUData
                {
                    Position = new Vector3(x * gridSystem.GridSize, 0, z * gridSystem.GridSize),
                    Color = GetBlendedColor(x, z, gridSystem, biomeList)
                };
            }
        }

        // 4. Átlőjük az adatokat a GPU-ba!
        cellDataBuffer.SetData(gpuDataArray);

        // 5. Megmondjuk a Materialnak, hogy hol találja az adatokat
        proceduralMaterial.SetBuffer("_CellDataBuffer", cellDataBuffer);

        // Beállítjuk a láthatósági dobozt (hogy a Unity ne cullolja ki)
        Vector3 center = new Vector3(gridSystem.Width * gridSystem.GridSize / 2f, 0, gridSystem.Height * gridSystem.GridSize / 2f);
        Vector3 size = new Vector3(gridSystem.Width * gridSystem.GridSize, 100f, gridSystem.Height * gridSystem.GridSize);
        renderBounds = new Bounds(center, size);
    }

    // A te Blending logikád, csak optimalizálva az új GridSystem-re
    private Color GetBlendedColor(int x, int z, GridSystem gridSystem, List<BiomeDataSO> biomeList)
    {
        Color blendedColor = Color.black;
        int validCells = 0;

        int[] dx = { -1, 0, -1, 0 };
        int[] dz = { -1, -1, 0, 0 };

        for (int i = 0; i < 4; i++)
        {
            int cellX = x + dx[i];
            int cellZ = z + dz[i];

            if (cellX >= 0 && cellX < gridSystem.Width && cellZ >= 0 && cellZ < gridSystem.Height)
            {
                // Közvetlen index alapú elérés, nulla overhead!
                byte biomeIndex = gridSystem.GetNode(cellX, cellZ).BiomeIndex;
                blendedColor += biomeList[biomeIndex].Color;
                validCells++;
            }
        }

        return validCells > 0 ? blendedColor / validCells : Color.white;
    }

    private void Update()
    {
        if (cellDataBuffer != null)
        {
            // EGYETLEN HÍVÁS: GPU, rajzold ki az összes cellát!
            Graphics.DrawMeshInstancedProcedural(tileMesh, 0, proceduralMaterial, renderBounds, cellDataBuffer.count);
        }
    }

    private void OnDestroy()
    {
        // NAGYON FONTOS: A ComputeBuffert kézzel kell felszabadítani!
        cellDataBuffer?.Release();
    }
}