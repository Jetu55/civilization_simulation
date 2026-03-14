using System;
using System.Collections.Generic;
using UnityEngine;

public class CitizenVisualizer : MonoBehaviour
{
    private CivilizationAIController civilizationManager;

    // Belső osztály a dinamikus (minden frame-ben változó) rajzoláshoz
    private class DynamicRenderGroup
    {
        public Mesh mesh;
        public Material material;

        // Előre lefoglalunk memóriát, hogy ne szemeteljünk frame-enként
        public List<Matrix4x4> matrices = new List<Matrix4x4>(1024);
        public List<Matrix4x4[]> batches = new List<Matrix4x4[]>();

        public DynamicRenderGroup(GameObject prefab)
        {
            MeshFilter mf = prefab.GetComponentInChildren<MeshFilter>();
            MeshRenderer mr = prefab.GetComponentInChildren<MeshRenderer>();

            if (mf == null || mr == null)
            {
                Debug.LogError($"GPU Instancing hiba: A(z) {prefab.name} prefabnak nincs MeshFilter vagy MeshRenderer komponense!");
                return;
            }

            mesh = mf.sharedMesh;
            material = mr.sharedMaterial;
        }

        public void Clear()
        {
            // A Clear() NEM dobja el a memóriát, csak nullázza a számlálót! (Nagyon gyors)
            matrices.Clear();
        }

        public void AddMatrix(Matrix4x4 matrix)
        {
            matrices.Add(matrix);
        }

        public void Draw()
        {
            if (mesh == null || material == null || matrices.Count == 0) return;

            int batchSize = 1023; // Unity limit
            int totalInstances = matrices.Count;
            int neededBatches = Mathf.CeilToInt((float)totalInstances / batchSize);

            // Biztosítjuk, hogy van elég tömbünk
            while (batches.Count < neededBatches)
            {
                batches.Add(new Matrix4x4[batchSize]);
            }

            for (int i = 0; i < neededBatches; i++)
            {
                int currentBatchSize = Mathf.Min(batchSize, totalInstances - i * batchSize);

                Matrix4x4[] currentArray = batches[i];

                // Ha ez a tömb nem teljesen teli (pl. csak 50 ember van az 1023-as helyett),
                // pontosan akkora tömböt kell csinálnunk, különben a Unity hibát dob a nullák miatt.
                //if (currentBatchSize != batchSize)
                //{
                //    currentArray = new Matrix4x4[currentBatchSize];
                //}

                // Átmásoljuk az aktuális frame adatait a rajzoló tömbbe
                matrices.CopyTo(i * batchSize, currentArray, 0, currentBatchSize);

                // KILÖVÉS A GPU-NAK
                Graphics.DrawMeshInstanced(mesh, 0, material, currentArray, currentBatchSize);
            }
        }
    }

    private Dictionary<GameObject, DynamicRenderGroup> renderGroups = new Dictionary<GameObject, DynamicRenderGroup>();

    public void Init(CivilizationAIController manager)
    {
        if (manager == null) throw new ArgumentNullException(nameof(manager));
        this.civilizationManager = manager;
    }

    private void Update()
    {
        //optimalizáció: Nem kell minden frame-ben megcsinálni a távolság számítást, elég mondjuk 10 frame-enként, vagy amikor a kamera jelentősen elmozdul
        /*
        Camera cam = Camera.main;
        Vector3 cameraPos = cam.transform.position;

        float maxDistance = 150f;
        float maxDistanceSqr = maxDistance * maxDistance;
        */

        if (civilizationManager == null) return;

        // 1. LÉPÉS: Kiürítjük az előző frame rajzolási adatait
        foreach (var group in renderGroups.Values)
        {
            group.Clear();
        }

        // 2. LÉPÉS: Begyűjtjük az aktuális állapotot a Menedzsertől
        IReadOnlyList<CitizenEntity> citizens = civilizationManager.Citizens;
        foreach (var citizen in citizens)
        {
            //optimalizáció
            /*
            Vector3 diff = citizen.WorldPosition - cameraPos;

            if (diff.sqrMagnitude > maxDistanceSqr)
                continue;
            */
            //Vector3 viewport = cam.WorldToViewportPoint(citizen.WorldPosition);

            //if (viewport.z < 0 ||
            //    viewport.x < -0.1f || viewport.x > 1.1f ||
            //    viewport.y < -0.1f || viewport.y > 1.1f)
            //    continue;

            GameObject prefab = citizen.VisualPrefab;
            if (prefab == null) continue;

            if (!renderGroups.ContainsKey(prefab))
            {
                renderGroups[prefab] = new DynamicRenderGroup(prefab);
            }

            // Forgatás kiszámítása a mozgás iránya alapján
            Quaternion rotation = Quaternion.identity;
            Vector3 moveDir = citizen.TargetWorldPosition - citizen.WorldPosition;

            if (moveDir.sqrMagnitude > 0.001f)
            {
                float angle = Mathf.Atan2(moveDir.x, moveDir.z) * Mathf.Rad2Deg;
                rotation = Quaternion.Euler(0f, angle, 0f);
            }

            // Mátrix generálása és hozzáadása a csoporthoz
            Matrix4x4 matrix = Matrix4x4.TRS(citizen.WorldPosition, rotation, Vector3.one);
            renderGroups[prefab].AddMatrix(matrix);
        }

        // 3. LÉPÉS: Kirajzoljuk az összes csoportot
        foreach (var group in renderGroups.Values)
        {
            group.Draw();
        }
    }
}