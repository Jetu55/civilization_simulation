using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GameSpeedUIController : MonoBehaviour
{
    private Button speed1;
    private Button speed2;
    private Button speed3;

    private void Awake()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        VisualElement root = uiDocument.rootVisualElement;
        VisualElement panel = root.Q<VisualElement>("GameSpeedPanel");
        speed1 = panel.Q<Button>("1xSpeedBtn");
        speed2 = panel.Q<Button>("2xSpeedBtn");
        speed3 = panel.Q<Button>("3xSpeedBtn");

        speed1.clicked += () => GameSpeed(1);
        speed2.clicked += () => GameSpeed(2);
        speed3.clicked += () => GameSpeed(3);
    }

    private void GameSpeed(int speedScale)
    {
        Time.timeScale = speedScale;
    }
}
