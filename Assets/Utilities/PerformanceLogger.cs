using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;

public static class PerformanceLogger
{
    static Dictionary<string, double> TotalRuntimeDict = new();
    static Dictionary<string, long> ExecutionCountDict = new();
    static long sessionStartTimestamp;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        TotalRuntimeDict.Clear();
        ExecutionCountDict.Clear();
        sessionStartTimestamp = Stopwatch.GetTimestamp();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static ProfilerSample Sample(string markerName)
    {
        return new ProfilerSample(markerName);
    }

    public static void Record(string profilerName, double elapsedMillis)
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (!TotalRuntimeDict.TryGetValue(profilerName, out double currentTotal))
        {
            TotalRuntimeDict[profilerName] = elapsedMillis;
            ExecutionCountDict[profilerName] = 1;
            return;
        }

        TotalRuntimeDict[profilerName] = currentTotal + elapsedMillis;
        ExecutionCountDict[profilerName]++;
#endif
    }

    public static string GetRuntimeInfoLog()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        long sessionElapsedTicks = Stopwatch.GetTimestamp() - sessionStartTimestamp;
        double uptimeMillis = (double)sessionElapsedTicks / Stopwatch.Frequency * 1000.0;
        double measuredSum = 0.0;

        foreach (double val in TotalRuntimeDict.Values)
        {
            measuredSum += val;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("<b><color=#4EC9B0>=== Performance Profiler Summary ===</color></b>");
        sb.AppendLine($"System uptime: <b>{uptimeMillis / 1000.0:F2}s</b> | Total recorded script runtime: <b>{measuredSum / 1000.0:F2}s</b>\n");

        foreach (var kvp in TotalRuntimeDict)
        {
            string key = kvp.Key;
            double timeMs = kvp.Value;
            long calls = ExecutionCountDict[key];
            double avgMs = timeMs / calls;
            double measuredPercent = measuredSum > 0 ? (timeMs / measuredSum) * 100.0 : 0.0;
            double uptimePercent = uptimeMillis > 0 ? (timeMs / uptimeMillis) * 100.0 : 0.0;

            sb.AppendLine($"<b>[{key}]</b> (Calls: {calls})");
            sb.AppendLine($"   Total time: <b>{timeMs:F2} ms</b> | Avg: <b>{avgMs:F4} ms/call</b>");
            sb.AppendLine($"   Share: <b>{measuredPercent:F1}%</b> (recorded) | <b>{uptimePercent:F1}%</b> (full uptime)");
            sb.AppendLine("--------------------------------------------------");
        }

        return sb.ToString();
#else
        return string.Empty;
#endif
    }
}

public readonly ref struct ProfilerSample
{
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    private readonly string markerName;
    private readonly long startTimestamp;

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public ProfilerSample(string markerName)
    {
        this.markerName = markerName;
        Profiler.BeginSample(markerName);
        this.startTimestamp = Stopwatch.GetTimestamp();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Dispose()
    {
        long elapsed = Stopwatch.GetTimestamp() - startTimestamp;
        Profiler.EndSample();
        double millis = (double)elapsed / Stopwatch.Frequency * 1000.0;
        PerformanceLogger.Record(markerName, millis);
    }
#else
    public ProfilerSample(string markerName) { }
    public void Dispose() { }
#endif
}