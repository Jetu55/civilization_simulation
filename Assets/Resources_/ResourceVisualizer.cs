using System.Collections.Generic;
using Random = UnityEngine.Random;
using UnityEngine;

public class ResourceVisualizer : MonoBehaviour
{
    GridEvents gridEvents;
    float gridSize;

    Dictionary<GameObject, ResourceGroupRenderer> renderGroups = new Dictionary<GameObject, ResourceGroupRenderer>();

    Dictionary<IGridEntity, EntityVisualData> entityVisualMapping = new Dictionary<IGridEntity, EntityVisualData>();

    struct EntityVisualData
    {
        public GameObject Prefab;
        public Matrix4x4 Matrix;
    }

    public void Init(GridEvents gridEvents, float gridSize)
    {
        this.gridEvents = gridEvents;
        this.gridSize = gridSize;
        this.gridEvents.OnEntityAdded += HandleEntityAdded;
        this.gridEvents.OnEntityRemoved += HandleEntityRemoved;

    }

    private void HandleEntityAdded(IGridEntity entity)
    {
        if(entity is ResourceEntity resource)
        {
            // Elkérünk egy random prefabot a ResourceDataSO-tól
            GameObject prefab = resource.ResourceData.GetPrefab();
            if (prefab == null) return;

            // Ha ehhez a prefabhoz még nincs RenderGroup, létrehozzuk
            if (!renderGroups.ContainsKey(prefab))
            {
                renderGroups[prefab] = new ResourceGroupRenderer(prefab);
            }

            // Kiszámoljuk a 3D-s pozíciót a Grid koordinátákból
            Vector3 position = new Vector3(
                entity.Position.x * gridSize + (0.5f + Random.Range(-0.15f, 0.15f)) * gridSize,
                0,
                entity.Position.y * gridSize + (0.5f + Random.Range(-0.15f, 0.15f)) * gridSize);

            // Adunk neki egy pici random forgatást Y tengelyen és egy kis méretbeli variációt, hogy ne legyen steril
            Quaternion rotation = Quaternion.Euler(Random.Range(-5f, 5f), Random.Range(0f, 360f), 0);
            Vector3 scale = Vector3.one * Random.Range(0.2f, 0.4f);

            // Mátrix generálása (TRS = Translate, Rotate, Scale)
            Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, scale);

            // Hozzáadjuk a csoporthoz és elmentjük a mappinget
            renderGroups[prefab].AddInstance(matrix);

            entityVisualMapping[entity] = new EntityVisualData
            {
                Prefab = prefab,
                Matrix = matrix
            };
        }
    }

    private void HandleEntityRemoved(IGridEntity entity)
    {
        if (entityVisualMapping.TryGetValue(entity, out EntityVisualData visualData))
        {
            // Kivesszük a csoporthoz tartozó mátrixok közül
            if (renderGroups.TryGetValue(visualData.Prefab, out ResourceGroupRenderer group))
            {
                group.RemoveInstance(visualData.Matrix);
            }

            // Töröljük a nyilvántartásból
            entityVisualMapping.Remove(entity);
        }
    }

    private void OnDestroy()
    {
        gridEvents.OnEntityAdded -= HandleEntityAdded;
        gridEvents.OnEntityRemoved -= HandleEntityRemoved;
    }

    // Update is called once per frame
    void Update()
    {
        foreach (var group in renderGroups.Values)
        {
            group.Draw();
        }
    }
}
