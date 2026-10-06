using TMPro;
using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text fpsText;
    [SerializeField] private float updateInterval = 0.25f;
    [SerializeField] private int sampleCount = 300;

    private float[] frameTimes;
    private int frameIndex;
    private int sampleCountActual;

    private float updateTimer;

    private void Awake()
    {
        frameTimes = new float[sampleCount];
    }

    private void Update()
    {
        // Minden frame-ben csak eltároljuk a frame time-ot.
        frameTimes[frameIndex] = Time.unscaledDeltaTime;

        frameIndex = (frameIndex + 1) % sampleCount;
        sampleCountActual = Mathf.Min(sampleCountActual + 1, sampleCount);

        updateTimer += Time.unscaledDeltaTime;

        if (updateTimer >= updateInterval)
        {
            updateTimer = 0f;
            UpdateText();
        }
    }

    private void UpdateText()
    {
        if (sampleCountActual == 0)
            return;

        float currentFPS = 1f / Time.unscaledDeltaTime;

        float totalTime = 0f;

        for (int i = 0; i < sampleCountActual; i++)
            totalTime += frameTimes[i];

        float averageFPS = sampleCountActual / totalTime;

        // 1% low:
        // A leglassabb 1% frame-ek átlagos FPS-e.
        int onePercentCount = Mathf.Max(1, Mathf.CeilToInt(sampleCountActual * 0.01f));

        // Másolat kell, hogy ne rendezzük át az eredeti circular buffert.
        float[] sortedTimes = new float[sampleCountActual];

        for (int i = 0; i < sampleCountActual; i++)
            sortedTimes[i] = frameTimes[i];

        System.Array.Sort(sortedTimes);

        float onePercentTime = 0f;

        for (int i = sampleCountActual - onePercentCount; i < sampleCountActual; i++)
            onePercentTime += sortedTimes[i];

        float onePercentLow = onePercentCount / onePercentTime;

        fpsText.text =
            $"FPS: {currentFPS:F0}\n" +
            $"AVG: {averageFPS:F0}\n" +
            $"1% LOW: {onePercentLow:F0}";
    }
}