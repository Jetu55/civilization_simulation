using UnityEngine;


[CreateAssetMenu(fileName = "Settings", menuName = "Settings/Settings")]
public class SettingsSO : ScriptableObject
{
    [SerializeField] float cameraSpeed;
    public float CameraSpeed => cameraSpeed;

    [SerializeField] float maxFov;
    public float MaxFov => maxFov;

    [SerializeField] float minFov;
    public float MinFov => minFov;

    [SerializeField] float fovSpeed;
    public float FovSpeed => fovSpeed;

    [SerializeField] float defaultFov;
    public float DefaultFov => defaultFov;
}