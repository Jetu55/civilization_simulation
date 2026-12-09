using System.Collections.Generic;
using System.Linq;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Random = Unity.Mathematics.Random;
using URandom = UnityEngine.Random;

public static class GridGenerator
{
    const int CIRCLE_COUNT = 140;
    const int MIN_CIRCLE_RADIUS = 35;
    const int MAX_CIRCLE_RADIUS = 115;
    const int DISTORTION_PASSES = 10;
    const int DISTORTION_CHANCE = 2;

    public static void GenerateBiomes(List<BiomeDataSO> biomeList, GridSystem gridSystem, GridEvents gridEvents, float resourceChanceModifier, uint seed)
    {
        int width = gridSystem.Width;
        int height = gridSystem.Height;
        int[] map = DistortedCircleMapGenerationMultiThread(biomeList, gridSystem, seed);
        IGridEntity[] entities = GenerateResources(biomeList, gridSystem, map, gridEvents, resourceChanceModifier);

        for (int z = 0; z < height; z++)
        {
            for (int x = 0; x < width; x++)
            {
                gridSystem.InitialSetBiome(x, z, (byte)map[x + z * width]);
                if (entities[x + z * width] != null)
                {
                    gridSystem.PlaceEntity(x, z, entities[x + z * width]);
                }
            }
        }

    }

    private static IGridEntity[] GenerateResources(List<BiomeDataSO> biomeList, GridSystem gridSystem, int[] biomeMap, GridEvents gridEvents, float resourceChanceModifier)
    {
        int width = gridSystem.Width;
        int height = gridSystem.Height;

        IGridEntity[] entities = new IGridEntity[width * height];
        int count = 0;

        for (int z = 0; z < height; z++)
        {
            for (int x = 0; x < width; x++)
            {
                int index = x + z * width;
                float random = URandom.Range(0f, 1f);
                BiomeDataSO biome = biomeList[biomeMap[index]];
                if (random <= biome.ResourceSpawnChance * resourceChanceModifier && biome.SpawnableResources != null && biome.SpawnableResources.Any())
                {
                    CustomRandom customRandom = new CustomRandom(biome.GetResourceWeightList());
                    int selectedResourceIndex = customRandom.GetRandom();

                    ResourceDataSO resourceData = biome.SpawnableResources[selectedResourceIndex].Resource;

                    ResourceEntity resourceEntity = new ResourceEntity(resourceData, new Vector2Int(x, z), gridEvents);
                    entities[index] = resourceEntity;
                    count++;
                }
            }
        }
        Debug.Log("Resource count: " + count);
        return entities;
    }

    private static int[] DistortedCircleMapGenerationMultiThread(List<BiomeDataSO> biomeList, GridSystem gridSystem, uint seed)
    {
        int width = gridSystem.Width;
        int height = gridSystem.Height;

        int totalCells = width * height;

        int[] finalMap = new int[totalCells];

        NativeArray<int> mapRead = new NativeArray<int>(totalCells, Allocator.TempJob);
        NativeArray<int> mapWrite = new NativeArray<int>(totalCells, Allocator.TempJob);
        NativeArray<int4> origos = new NativeArray<int4>(CIRCLE_COUNT, Allocator.TempJob);

        Random random = new Random(seed);

        for (int i = 0; i < CIRCLE_COUNT; i++)
        {
            origos[i] = new int4(random.NextInt(0, width), random.NextInt(0, height), random.NextInt(MIN_CIRCLE_RADIUS, MAX_CIRCLE_RADIUS), random.NextInt(0, biomeList.Count));
        }

        using (mapRead)
        {
            using (mapWrite)
            {
                using (origos)
                {
                    var generateJob = new GenerateBaseMapJob
                    {
                        width = width,
                        circleCount = CIRCLE_COUNT,
                        origos = origos,
                        map = mapRead
                    };

                    JobHandle currentHandle = generateJob.ScheduleParallel(totalCells, 64, default);

                    NativeArray<int> currentRead = mapRead;
                    NativeArray<int> currentWrite = mapWrite;

                    NativeArray<int> displacement = new NativeArray<int>(4, Allocator.TempJob);
                    displacement[0] = width;
                    displacement[1] = 1;
                    displacement[2] = -width;
                    displacement[3] = -1;
                    using (displacement)
                    {
                        for (int t = 0; t < DISTORTION_PASSES; t++)
                        {
                            var smoothJob = new MapDistortionJob
                            {
                                width = width,
                                height = height,
                                distortionChance = DISTORTION_CHANCE,
                                iteration = t,
                                displacement = displacement,
                                mapRead = currentRead,
                                mapWrite = currentWrite
                            };

                            currentHandle = smoothJob.ScheduleParallel(totalCells, 64, currentHandle);

                            var temp = currentRead;
                            currentRead = currentWrite;
                            currentWrite = temp;
                        }

                        currentHandle.Complete();
                        currentRead.CopyTo(finalMap);
                    }
                }
            }
        }
        return finalMap;
    }

    [BurstCompile]
    public struct GenerateBaseMapJob : IJobFor
    {
        const float NOISE_STRENGTH = 40f;
        public int width;
        public int circleCount;

        [ReadOnly] public NativeArray<int4> origos;
        [WriteOnly] public NativeArray<int> map;

        public void Execute(int index)
        {
            int x = index % width;
            int z = index / width;

            int biomeIndex = 0;

            for (int i = 0; i < circleCount; i++)
            {
                int baseRadius = origos[i].z;
                int Dx = x - origos[i].x;
                int Dz = z - origos[i].y;

                int sqDist = Dx * Dx + Dz * Dz;

                float maxRadius = baseRadius + NOISE_STRENGTH;
                if (sqDist > maxRadius * maxRadius)
                {
                    continue;
                }

                float minRadius = baseRadius - NOISE_STRENGTH;
                if (minRadius > 0 && sqDist < minRadius * minRadius)
                {
                    biomeIndex = origos[i].w;
                    break;
                }

                float noiseValue = noise.cnoise(new float2((x + i * 1000) * 0.05f, (z + i * 1000) * 0.05f));
                float distortedRadius = baseRadius + noiseValue * NOISE_STRENGTH;

                if (sqDist < distortedRadius * distortedRadius)
                {
                    biomeIndex = origos[i].w;
                    break;
                }
            }

            map[index] = biomeIndex;
        }
    }

    [BurstCompile]
    private struct MapDistortionJob : IJobFor
    {
        public int width;
        public int height;
        public int distortionChance;
        public int iteration;

        [ReadOnly] public NativeArray<int> displacement;
        [ReadOnly] public NativeArray<int> mapRead;
        [WriteOnly] public NativeArray<int> mapWrite;

        public void Execute(int index)
        {
            int x = index % width;
            int z = index / width;

            int biomeIndex = mapRead[index];

            uint seed = (uint)(index + 1 + (iteration * width * height));
            Random random = new Random(seed);

            for(int i = 0; i < 4; i++)
            {
                int neighborIndex = index + displacement[i];

                bool isRightEdge = (i == 1 && (x + 1) >= width);
                bool isLeftEdge = (i == 3 && (x - 1) < 0);

                if (neighborIndex >= 0 && neighborIndex < width * height && !isRightEdge && !isLeftEdge)
                {
                    if (random.NextInt(0, distortionChance) == 0)
                    {
                        biomeIndex = mapRead[neighborIndex];
                        break;
                    }
                }
            }
            mapWrite[index] = biomeIndex;
        }
    }
}
