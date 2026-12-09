using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Profiling;
using Debug = UnityEngine.Debug;

public class BenchmarkLogger : MonoBehaviour
{
    [Header("Optional References")]
    [SerializeField] private CivilizationManager civilizationManager;

    [Header("Timing & Auto-Stop")]
    [Tooltip("Ha igaz, a mintavételezés, mentés és leállítás a szimulációs időt (Time.timeScale) követi; az FPS mérés mindig valós időben történik.")]
    [SerializeField] private bool useSimulationTimeForIntervals = true;
    [Tooltip("Kezdeti Time.timeScale (0 vagy negatív érték esetén nem módosítja).")]
    [SerializeField] private float initialTimeScale = 0f;
    [Tooltip("Ennyi másodperc után automatikusan ment és leáll (<= 0 esetén nem áll le magától). Pl. x10 sebességnél 600 = 1 valós perc.")]
    [SerializeField] private float stopAfterSeconds = 600f;

    [Header("Sampling & Export")]
    [SerializeField] private string fileNamePrefix = "civsim_benchmark";
    [SerializeField] private float sampleIntervalSeconds = 1f;
    [SerializeField] private float saveIntervalSeconds = 30f;

    private StreamWriter writer;
    private string filePath;
    private bool stopped;

    private float realElapsedTotal;
    private float simElapsedTotal;

    private float sampleIntervalTimer;
    private float sampleRealTime;
    private int sampleFrames;

    private float windowIntervalTimer;
    private float windowRealTime;
    private int windowFrames;

    private float minFps = float.MaxValue;
    private float maxFps;

    private void Start()
    {
        if (initialTimeScale > 0f)
        {
            Time.timeScale = initialTimeScale;
        }

        string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Benchmarks"));
        try
        {
            Directory.CreateDirectory(folder);
        }
        catch
        {
            folder = Application.persistentDataPath;
            Directory.CreateDirectory(folder);
        }

        string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss", CultureInfo.InvariantCulture);
        filePath = Path.Combine(folder, $"{fileNamePrefix}_{timestamp}.csv");

        writer = new StreamWriter(filePath, false);
        writer.AutoFlush = true;
        writer.WriteLine("RealElapsedSec,SimElapsedSec,TimeScale,AvgFPS,MinFPS,MaxFPS,ProcessWorkingSetMB,AllocatedMB,ReservedMB,ManagedHeapMB,CivCount,CitizenCount,BuildingCount");

        Debug.Log($"[BenchmarkLogger] CSV naplózás elindult: {filePath}");
    }

    private void Update()
    {
        if (stopped) return;

        float realDt = Time.unscaledDeltaTime;
        float simDt = Time.deltaTime;
        if (realDt <= 0f) return;

        realElapsedTotal += realDt;
        simElapsedTotal += simDt;

        float intervalDt = useSimulationTimeForIntervals ? simDt : realDt;
        if (intervalDt <= 0f) return;

        sampleIntervalTimer += intervalDt;
        sampleRealTime += realDt;
        sampleFrames++;

        if (sampleIntervalTimer >= sampleIntervalSeconds)
        {
            float sampleFps = sampleFrames / sampleRealTime;
            if (sampleFps < minFps) minFps = sampleFps;
            if (sampleFps > maxFps) maxFps = sampleFps;

            windowIntervalTimer += sampleIntervalTimer;
            windowRealTime += sampleRealTime;
            windowFrames += sampleFrames;

            sampleIntervalTimer = 0f;
            sampleRealTime = 0f;
            sampleFrames = 0;
        }

        if (windowIntervalTimer + sampleIntervalTimer >= saveIntervalSeconds && (windowFrames + sampleFrames) > 0)
        {
            FlushWindow();
        }

        if (stopAfterSeconds > 0f)
        {
            float trackedElapsed = useSimulationTimeForIntervals ? simElapsedTotal : realElapsedTotal;
            if (trackedElapsed >= stopAfterSeconds)
            {
                StopAndQuit();
            }
        }
    }

    private void FlushWindow()
    {
        if (writer == null) return;

        if (sampleRealTime > 0f && sampleFrames > 0)
        {
            float tailFps = sampleFrames / sampleRealTime;
            if (tailFps < minFps) minFps = tailFps;
            if (tailFps > maxFps) maxFps = tailFps;

            windowIntervalTimer += sampleIntervalTimer;
            windowRealTime += sampleRealTime;
            windowFrames += sampleFrames;

            sampleIntervalTimer = 0f;
            sampleRealTime = 0f;
            sampleFrames = 0;
        }

        if (windowRealTime <= 0f || windowFrames <= 0) return;

        float avgFps = windowFrames / windowRealTime;
        if (minFps == float.MaxValue) minFps = avgFps;

        const float bytesToMb = 1f / (1024f * 1024f);
        float processWorkingSetMb = 0f;
        using (Process proc = Process.GetCurrentProcess())
        {
            processWorkingSetMb = proc.WorkingSet64 * bytesToMb;
        }
        float allocatedMb = Profiler.GetTotalAllocatedMemoryLong() * bytesToMb;
        float reservedMb = Profiler.GetTotalReservedMemoryLong() * bytesToMb;
        float managedMb = GC.GetTotalMemory(false) * bytesToMb;

        int civCount = 0;
        int citizenCount = 0;
        int buildingCount = 0;

        if (civilizationManager != null)
        {
            var civs = civilizationManager.Civilizations;
            civCount = civs.Count;
            for (int i = 0; i < civs.Count; i++)
            {
                Civilization civ = civs[i];
                citizenCount += civ.CivStatManager.CitizenCount;
                buildingCount += civ.BuildingManager.Buildings.Count;
            }
        }

        string line = string.Format(
            CultureInfo.InvariantCulture,
            "{0:F1},{1:F1},{2:F1},{3:F2},{4:F2},{5:F2},{6:F1},{7:F1},{8:F1},{9:F1},{10},{11},{12}",
            realElapsedTotal,
            simElapsedTotal,
            Time.timeScale,
            avgFps,
            minFps,
            maxFps,
            processWorkingSetMb,
            allocatedMb,
            reservedMb,
            managedMb,
            civCount,
            citizenCount,
            buildingCount
        );

        writer.WriteLine(line);

        windowIntervalTimer = 0f;
        windowRealTime = 0f;
        windowFrames = 0;
        minFps = float.MaxValue;
        maxFps = 0f;
    }

    private void StopAndQuit()
    {
        if (stopped) return;
        stopped = true;

        FlushWindow();
        if (writer != null)
        {
            writer.Dispose();
            writer = null;
        }

        Debug.Log($"[BenchmarkLogger] Mérés befejezve és lementve: {filePath}");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        if (writer != null)
        {
            FlushWindow();
            writer.Dispose();
            writer = null;
        }
    }
}
