using UnityEngine;


[CreateAssetMenu(fileName = "ControlSettings", menuName = "Settings/ControlSettings")]
public class ControlsSettings : ScriptableObject
{
    [SerializeField] float cameraSpeed;
    [SerializeField] float maxFov;
    [SerializeField] float minFov;

    [SerializeField] float maxY;
    [SerializeField] float minY;

    [SerializeField] float fovSpeed;
    [SerializeField] float ySpeed;
    [SerializeField] float defaultFov;

    public float CameraSpeed => cameraSpeed;
    public float MaxFov => maxFov;
    public float MinFov => minFov;
    public float FovSpeed => fovSpeed;
    public float DefaultFov => defaultFov;
    public float YSpeed => ySpeed;
    public float MinY => minY;
    public float MaxY => maxY;
}