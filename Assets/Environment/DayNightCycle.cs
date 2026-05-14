using System;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public class DayNightCycle : MonoBehaviour
{
    [SerializeField] private Transform sun;
    [SerializeField] private Light sunLight;
    [SerializeField] private Transform moon;
    [SerializeField] private Light moonLight;
    [SerializeField] private float speed;
    [SerializeField] private float daySpeed = 0.1666f;
    [SerializeField] private float nightSpeed = 0.25f;
    public bool IsDay { get; private set; } = true;

    private float sunIntensity;
    private float moonIntensity;
    public float CurrentIntensity()
    {
        if (IsDay) return sunIntensity;
        else return moonIntensity;
    }

    private HDAdditionalLightData sunHD;
    private HDAdditionalLightData moonHD;

    private float currentRotation = 0f;

    private float UpdateSunAndMoonInterval;
    private float updateFrameTime;

    private VisualSettings visualSettings;
    private GameEvents gameEvents;

    public void Init(VisualSettings visualSettings, GameEvents gameEvents)
    {
        if (visualSettings == null) throw new ArgumentNullException(nameof(visualSettings));
        if (gameEvents == null) throw new ArgumentNullException(nameof(gameEvents));

        this.visualSettings = visualSettings;
        this.gameEvents = gameEvents;
    }

    private void CheckDayNightTransition()
    {
        bool wasDay = IsDay;
        if (IsDay && currentRotation >= 180f)
        {
            IsDay = false;
        }
        else if (!IsDay && currentRotation < 1f)
        {
            IsDay = true;
        }

        if (wasDay != IsDay)
        {
            UpdateShadowsSettings();
            gameEvents.InvokeDayNightChanged(IsDay);
        }
    }

    private void UpdateShadowsSettings()
    {
        sunHD.EnableShadows(IsDay);
        moonHD.EnableShadows(!IsDay);

        sunLight.shadows = IsDay ? LightShadows.Soft : LightShadows.None;
        moonLight.shadows = IsDay ? LightShadows.None : LightShadows.Hard;
    }

    private IEnumerator RotateSunAndMoon()
    {
        while (true)
        {
            float speed = IsDay ? daySpeed : nightSpeed;
            currentRotation += speed * UpdateSunAndMoonInterval * this.speed;

            if (currentRotation >= 360f) currentRotation -= 360f;

            sun.rotation = Quaternion.Euler(currentRotation, 0f, 0f);
            moon.rotation = Quaternion.Euler((currentRotation + 180f) % 360f, 0f, 0f);

            CheckDayNightTransition();
            yield return new WaitForSeconds(UpdateSunAndMoonInterval);
        }
    }

    WaitForSeconds waitForUpdateTime;
    private IEnumerator UpdateShadow()
    {
        while (true)
        {
            if (IsDay) sunHD.RequestShadowMapRendering();
            else moonHD.RequestShadowMapRendering();

            yield return waitForUpdateTime;
        }
    }

    void Start()
    {
        UpdateSunAndMoonInterval = visualSettings.SunUpdateInterval;
        updateFrameTime = visualSettings.SunShadowUpdateTime;

        waitForUpdateTime = new WaitForSeconds(updateFrameTime);
        currentRotation = sun.eulerAngles.x;
        sunHD = sun.GetComponent<HDAdditionalLightData>();
        moonHD = moon.GetComponent<HDAdditionalLightData>();

        UpdateShadowsSettings();
        StartCoroutine(RotateSunAndMoon());
        StartCoroutine(UpdateShadow());

        sunIntensity = sunLight.intensity;
        moonIntensity = moonLight.intensity;
    }

    private void OnSunUpdateIntervalChanged(float time)
    {
        UpdateSunAndMoonInterval = time;
    }

    private void OnEnable()
    {
        //gameEvents.SunUpdateIntervalChanged += OnSunUpdateIntervalChanged;
    }

    private void OnDisable()
    {
        //gameEvents.SunUpdateIntervalChanged -= OnSunUpdateIntervalChanged;
    }
}
