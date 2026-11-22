using System;
using System.Collections.Generic;
using UnityEngine;

public class CitizenVisualizer : MonoBehaviour
{
    [SerializeField] Camera cam;
    [Inject] CivilizationManager civilizationManager;
    [Inject] GameEvents gameEvents;

    const float CITIZEN_ROTATION_SPEED = 4f;

    // 1. GC-fix: osztályszintre emelt Ray tömb
    readonly Ray[] screenRays = new Ray[4];
    readonly Dictionary<EntityId, DynamicRenderGroup> renderGroups = new Dictionary<EntityId, DynamicRenderGroup>();

    CameraPosition camPos;

    void Awake()
    {
        gameEvents.CameraHeightChanged += OnCameraHeightChanged;
    }

    private class DynamicRenderGroup
    {
        public Mesh mesh;
        public Material material;
        public List<Matrix4x4> matrices = new List<Matrix4x4>(1024);
        public List<Matrix4x4[]> batches = new List<Matrix4x4[]>();

        public DynamicRenderGroup(GameObject prefab)
        {
            MeshFilter mf = prefab.GetComponentInChildren<MeshFilter>();
            MeshRenderer mr = prefab.GetComponentInChildren<MeshRenderer>();

            if (mf == null || mr == null) return;
            mesh = mf.sharedMesh;
            material = mr.sharedMaterial;
        }

        public void Clear() { matrices.Clear(); }

        public void AddMatrix(Matrix4x4 matrix) { matrices.Add(matrix); }

        public void Draw()
        {
            if (mesh == null || material == null || matrices.Count == 0) return;

            int batchSize = 1023;
            int totalInstances = matrices.Count;
            int neededBatches = Mathf.CeilToInt((float)totalInstances / batchSize);

            while (batches.Count < neededBatches)
            {
                batches.Add(new Matrix4x4[batchSize]);
            }

            for (int i = 0; i < neededBatches; i++)
            {
                int currentBatchSize = Mathf.Min(batchSize, totalInstances - i * batchSize);
                Matrix4x4[] currentArray = batches[i];

                matrices.CopyTo(i * batchSize, currentArray, 0, currentBatchSize);

                // Csak a tényleges darabszámot (currentBatchSize) rajzoljuk ki
                Graphics.DrawMeshInstanced(mesh, 0, material, currentArray, currentBatchSize);
            }
        }
    }

    private void Update()
    {
        using (PerformanceLogger.Sample("CitizenVisualizer.Update.CalculationsBeforeDraw"))
        {
            if (camPos == CameraPosition.FAR) return;
            if (civilizationManager == null) return;

            foreach (var group in renderGroups.Values)
            {
                group.Clear();
            }

            Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

            screenRays[0] = cam.ViewportPointToRay(new Vector3(0, 0, 0));
            screenRays[1] = cam.ViewportPointToRay(new Vector3(1, 0, 0));
            screenRays[2] = cam.ViewportPointToRay(new Vector3(0, 1, 0));
            screenRays[3] = cam.ViewportPointToRay(new Vector3(1, 1, 0));

            float minX = float.MaxValue, maxX = float.MinValue;
            float minZ = float.MaxValue, maxZ = float.MinValue;

            for (int i = 0; i < 4; i++)
            {
                if (groundPlane.Raycast(screenRays[i], out float enter))
                {
                    Vector3 hitPoint = screenRays[i].GetPoint(enter);
                    minX = Mathf.Min(minX, hitPoint.x);
                    maxX = Mathf.Max(maxX, hitPoint.x);
                    minZ = Mathf.Min(minZ, hitPoint.z);
                    maxZ = Mathf.Max(maxZ, hitPoint.z);
                }
            }

            foreach (Civilization civ in civilizationManager.Civilizations)
            {
                IReadOnlyList<CitizenEntity> citizens = civ.CitizenManager.Citizens;
                int citizenCount = citizens.Count;

                for (int i = 0; i < citizenCount; i++)
                {
                    CitizenEntity citizen = citizens[i];
                    Vector3 citizenWorldPos = citizen.WorldPosition;

                    if (citizenWorldPos.x < minX || citizenWorldPos.x > maxX || citizenWorldPos.z < minZ || citizenWorldPos.z > maxZ) continue;

                    GameObject prefab = citizen.VisualPrefab;
                    if (prefab == null) continue;

                    EntityId prefabId = prefab.GetEntityId();
                    if (!renderGroups.TryGetValue(prefabId, out DynamicRenderGroup group))
                    {
                        group = new DynamicRenderGroup(prefab);
                        renderGroups.Add(prefabId, group);
                    }

                    Quaternion rotation = Quaternion.identity;

                    if (camPos == CameraPosition.CLOSE)
                    {
                        Vector3 moveDir = citizen.TargetWorldPosition - citizenWorldPos;

                        if (moveDir.sqrMagnitude > 0.001f)
                        {
                            float angle = Mathf.Atan2(moveDir.x, moveDir.z) * Mathf.Rad2Deg;
                            rotation = Quaternion.Euler(0f, angle, 0f);
                        }
                    }

                    Matrix4x4 matrix = Matrix4x4.TRS(citizenWorldPos, rotation, Vector3.one);
                    group.AddMatrix(matrix);
                }
            }
        }

        using (PerformanceLogger.Sample("CitizenVisualizer.Update.DrawGroups"))
        {
            foreach (var group in renderGroups.Values)
            {
                group.Draw();
            }
        }
    }

    void OnCameraHeightChanged(CameraPosition cameraPosition)
    {
        camPos = cameraPosition;
    }
}