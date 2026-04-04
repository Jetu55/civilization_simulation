using System.Collections.Generic;
using UnityEngine;

public class TerritoryVisualizer : MonoBehaviour
{
    private GridSystem gridSystem;
    private float gridSize;

    [Header("Rendering Settings")]
    [SerializeField] private Mesh overlayMesh; // Egy sima 1x1-es lapos Quad (felfelé nézve)
    [SerializeField] private Material overlayMaterial; // Instanced-kompatibilis, félig átlátszó (Transparent) Material!
    [SerializeField] private float heightOffset = 0.05f; // Milyen magasan lebegjen a talaj felett, hogy ne villogjon (Z-fighting)

    // Frakciók cella-mátrixai
    private Dictionary<byte, List<Matrix4x4>> factionBorderCells = new Dictionary<byte, List<Matrix4x4>>();

    // Frakciók egyedi színei
    private Dictionary<byte, MaterialPropertyBlock> factionBlocks = new Dictionary<byte, MaterialPropertyBlock>();

    public void Init(GridSystem gridSystem, float gridSize)
    {
        this.gridSystem = gridSystem;
        this.gridSize = gridSize;
    }

    // Ezt a függvényt hívod a BuildingManagerből, miután frissült a terület!
    public void UpdateTerritory(byte civID, Vector2Int center, int territoryRadius, Color civColor, int buildingWidth, int buildingHeight)
    {
        if (!factionBorderCells.ContainsKey(civID))
        {
            factionBorderCells[civID] = new List<Matrix4x4>();

            MaterialPropertyBlock block = new MaterialPropertyBlock();
            // A "_BaseColor" URP/HDRP esetén, standard shader esetén "_Color"
            block.SetColor("_BaseColor", Color.blue);
            factionBlocks[civID] = block;
        }

        // 1. Határoló doboz (A sugár + 2 cella ráhagyás, hogy a régi peremeket is elérjük)
        int minX = Mathf.Max(0, center.x - territoryRadius - buildingWidth);
        int maxX = Mathf.Min(gridSystem.Width - 1, center.x + territoryRadius + buildingWidth);
        int minZ = Mathf.Max(0, center.y - territoryRadius - buildingHeight);
        int maxZ = Mathf.Min(gridSystem.Height - 1, center.y + territoryRadius + buildingHeight);

        // A törléshez a világkoordinátákat is kiterjesztjük egy kicsit (biztonsági ráhagyás)
        float minWorldX = (minX - 0.5f) * gridSize;
        float maxWorldX = (maxX + 1.5f) * gridSize;
        float minWorldZ = (minZ - 0.5f) * gridSize;
        float maxWorldZ = (maxZ + 1.5f) * gridSize;

        // 2. GYORS TÖRLÉS: Kiveszünk minden olyan mátrixot ebből a listából, ami az érintett zónába esik
        factionBorderCells[civID].RemoveAll(m =>
        {
            Vector3 pos = m.GetColumn(3); // Kinyerjük a Matrix pozícióját
            return pos.x >= minWorldX && pos.x <= maxWorldX && pos.z >= minWorldZ && pos.z <= maxWorldZ;
        });

        // 3. LOKÁLIS ÚJRASZÁMOLÁS (Csak a Perem-cellákat keressük)
        int[] dx = { 0, 0, 1, -1 };
        int[] dz = { 1, -1, 0, 0 };

        for (int x = minX-1; x <= maxX+1; x++)
        {
            for (int z = minZ-1; z <= maxZ+1; z++)
            {
                // Ha ez a mi cellánk...
                if (gridSystem.GetNode(x, z).OwnerID == civID)
                {
                    bool isBorderCell = false;

                    // ...megnézzük a szomszédokat
                    for (int i = 0; i < 4; i++)
                    {
                        int nx = x + dx[i];
                        int nz = z + dz[i];

                        // Ha van olyan szomszéd, ami pályán kívüli, VAGY másé/semleges -> ez egy Perem-Cella!
                        if (nx < 0 || nx >= gridSystem.Width || nz < 0 || nz >= gridSystem.Height ||
                            gridSystem.GetNode(nx, nz).OwnerID != civID)
                        {
                            isBorderCell = true;
                            break; // Elég egy idegen szomszédot találni, utána nem kell tovább vizsgálni!
                        }
                    }

                    // Ha peremcella, leteszünk ide egy színes Quad-ot!
                    if (isBorderCell)
                    {
                        CalculateCellMatrix(x, z, civID);
                    }
                }
            }
        }
    }

    // Ezt a függvényt hívod a BuildingManagerből, miután frissült a terület!
    public void UpdateTerritory2(byte civID, Vector2Int center, int territoryRadius, Color civColor, int buildingWidth, int buildingHeight)
    {
        if (!factionBorderCells.ContainsKey(civID))
        {
            factionBorderCells[civID] = new List<Matrix4x4>();

            MaterialPropertyBlock block = new MaterialPropertyBlock();
            // A "_BaseColor" URP/HDRP esetén, standard shader esetén "_Color"
            block.SetColor("_BaseColor", Color.blue);
            factionBlocks[civID] = block;
        }

        // 1. Határoló doboz (A sugár + 2 cella ráhagyás, hogy a régi peremeket is elérjük)
        int minX = Mathf.Max(0, center.x - territoryRadius - buildingWidth);
        int maxX = Mathf.Min(gridSystem.Width - 1, center.x + territoryRadius + buildingWidth);
        int minZ = Mathf.Max(0, center.y - territoryRadius - buildingHeight);
        int maxZ = Mathf.Min(gridSystem.Height - 1, center.y + territoryRadius + buildingHeight);

        // A törléshez a világkoordinátákat is kiterjesztjük egy kicsit (biztonsági ráhagyás)
        float minWorldX = (minX - 0.5f) * gridSize;
        float maxWorldX = (maxX + 1.5f) * gridSize;
        float minWorldZ = (minZ - 0.5f) * gridSize;
        float maxWorldZ = (maxZ + 1.5f) * gridSize;

        // 2. GYORS TÖRLÉS: Kiveszünk minden olyan mátrixot ebből a listából, ami az érintett zónába esik
        factionBorderCells[civID].RemoveAll(m =>
        {
            Vector3 pos = m.GetColumn(3); // Kinyerjük a Matrix pozícióját
            return pos.x >= minWorldX && pos.x <= maxWorldX && pos.z >= minWorldZ && pos.z <= maxWorldZ;
        });

        // 3. LOKÁLIS ÚJRASZÁMOLÁS (Csak a Perem-cellákat keressük)
        int[] dx = { 0, 0, 1, -1 };
        int[] dz = { 1, -1, 0, 0 };

        for (int x = minX; x <= maxX; x++)
        {
            for (int z = minZ; z <= maxZ; z++)
            {
                // Ha ez a mi cellánk...
                if (gridSystem.GetNode(x, z).OwnerID == civID)
                {
                    bool isBorderCell = false;

                    // ...megnézzük a szomszédokat
                    for (int i = 0; i < 4; i++)
                    {
                        int nx = x + dx[i];
                        int nz = z + dz[i];

                        // Ha van olyan szomszéd, ami pályán kívüli, VAGY másé/semleges -> ez egy Perem-Cella!
                        if (nx < 0 || nx >= gridSystem.Width || nz < 0 || nz >= gridSystem.Height ||
                            gridSystem.GetNode(nx, nz).OwnerID != civID)
                        {
                            isBorderCell = true;
                            break; // Elég egy idegen szomszédot találni, utána nem kell tovább vizsgálni!
                        }
                    }

                    // Ha peremcella, leteszünk ide egy színes Quad-ot!
                    if (isBorderCell)
                    {
                        CalculateCellMatrix(x, z, civID);
                    }
                }
            }
        }
    }

    private void CalculateCellMatrix(int x, int z, byte civID)
    {
        // A Quad pontosan a cella közepére kerül
        Vector3 spawnPos = new Vector3(x * gridSize + gridSize / 2, heightOffset, z * gridSize + gridSize / 2);

        // Quad esetén alapból a Z tengely felé néz, szóval le kell forgatni az X tengely mentén, hogy ráfeküdjön a talajra
        Quaternion rotation = Quaternion.Euler(90, 0, 0);

        // A mérete pontosan 1x1 rácsegység
        Vector3 scale = new Vector3(gridSize, gridSize, 1f);

        Matrix4x4 matrix = Matrix4x4.TRS(spawnPos, rotation, scale);
        factionBorderCells[civID].Add(matrix);
    }

    private void Update()
    {
        if (overlayMesh == null || overlayMaterial == null) return;

        // Renderelés GPU Instancinggal
        foreach (var kvp in factionBorderCells)
        {
            byte civID = kvp.Key;
            List<Matrix4x4> matrices = kvp.Value;

            if (matrices.Count == 0) continue;

            for (int i = 0; i < matrices.Count; i += 1023)
            {
                int count = Mathf.Min(1023, matrices.Count - i);
                List<Matrix4x4> batch = matrices.GetRange(i, count);

                Graphics.DrawMeshInstanced(
                    overlayMesh,
                    0,
                    overlayMaterial,
                    batch,
                    factionBlocks[civID] // Itt adjuk át az átlátszó civilizációs színt!
                );
            }
        }
    }
}