using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

public class GridGenerator
{
    List<BiomeDataSO> biomeList;
    const int CIRCLE_COUNT = 140;
    const int MIN_CIRCLE_RADIUS = 35;
    const int MAX_CIRCLE_RADIUS = 115;
    const int DISTORTION_PASSES = 10;
    const int DISTORTION_CHANCE = 2;

    public GridGenerator(List<BiomeDataSO> biomeList)
    {
        this.biomeList = biomeList;
    }
    public void GenerateBiomes(GridSystem gridSystem)
    {
        int width = gridSystem.Width;
        int height = gridSystem.Height;
        int[] map = DistortedCircleMapGenerationMultiThread(gridSystem);

        for (int z = 0; z < height; z++)
        {
            for (int x = 0; x < width; x++)
            {
                gridSystem.InitialBiomeSet(x, z, biomeList[map[x + z * width]]);
            }
        }
    }

    private int[] DistortedCircleBiomeGeneration(GridSystem gridSystem)
    {
        int width = gridSystem.Width;
        int height = gridSystem.Height;
        int[] map = new int[width * height];

        //1. szam az x, 2. szam a z, 3. a körhöz tartozó sugár, 4. melyik biome lesz
        int4[] origos = new int4[CIRCLE_COUNT];
        Random random = new Random();

        for (int i = 0; i < CIRCLE_COUNT; i++)
        {
            origos[i] = new int4(random.NextInt(0, width), random.NextInt(0, height), random.NextInt(MIN_CIRCLE_RADIUS, MAX_CIRCLE_RADIUS), random.NextInt(0, biomeList.Count));
        }



        for (int z = 0; z < height; z++)
        {
            for (int x = 0; x < width; x++)
            {
                for (int i = 0; i < CIRCLE_COUNT; i++)
                {
                    float Dx = x - origos[i].x;
                    float Dz = z - origos[i].y;

                    float baseRadius = origos[i].z;

                    float noise = UnityEngine.Mathf.PerlinNoise(
                        (x + i * 1000) * 0.05f,
                        (z + i * 1000) * 0.05f
                    );

                    float distortedRadius = baseRadius + (noise - 0.5f) * 40f;

                    if (Dx * Dx + Dz * Dz < distortedRadius * distortedRadius)
                    {
                        map[x + z * width] = (int)origos[i].w;
                        break;
                    }
                    /*
                    float range = (origos[i].X - x) * (origos[i].X - x) + (origos[i].Y - z) * (origos[i].Y - z);
                    float radiusSize = origos[i].Z * origos[i].Z;
                    if (range < radiusSize)
                    {
                        map[x, z] = (int)origos[i].W;
                        break;
                    }
                    */
                }
            }
        }



        //int[] dx = { 1, 1, 1, 0, -1, 0, -1, -1, 0 };
        //int[] dz = { -1, 0, 1, 1, 1, -1, -1, 0, 0 };
        int[] displacement = { height, 1, -height, -1 };

        for (int t = 0; t < 10; t++)
        {
            for (int z = 0; z < height; z++)
            {
                for (int x = 0; x < width; x++)
                {
                    int biomeIndex = map[x + z * width];
                    for (int i = 0; i < 4; i++)
                    {
                        int index = x + z * height + displacement[i];
                        if (index >= 0 && index < width*height)
                        {
                            int ran = random.NextInt(0, DISTORTION_CHANCE);
                            if (ran == 0)
                            {
                                biomeIndex = map[index];
                                break;
                            }
                        }
                    }
                    map[x + z * width] = biomeIndex;
                }
            }

        }

        return map;
    }

    private int[] DistortedCircleMapGenerationMultiThread(GridSystem gridSystem)
    {
        int width = gridSystem.Width;
        int height = gridSystem.Height;

        int totalCells = width * height;

        int[] finalMap = new int[totalCells];

        NativeArray<int> mapRead = new NativeArray<int>(totalCells, Allocator.TempJob);
        NativeArray<int> mapWrite = new NativeArray<int>(totalCells, Allocator.TempJob);
        NativeArray<int4> origos = new NativeArray<int4>(CIRCLE_COUNT, Allocator.TempJob);

        Random random = new Random(2168);

        for (int i = 0; i < CIRCLE_COUNT; i++)
        {
            origos[i] = new int4(random.NextInt(0, width), random.NextInt(0, height), random.NextInt(MIN_CIRCLE_RADIUS, MAX_CIRCLE_RADIUS), random.NextInt(0, biomeList.Count));
        }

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

        mapRead.Dispose();
        mapWrite.Dispose();
        origos.Dispose();
        displacement.Dispose();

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
