using UnityEngine;


[CreateAssetMenu(fileName = "ControlSettings", menuName = "Settings/ControlSettings")]
public class ControlsSettings : ScriptableObject
{
    [SerializeField] float cameraSpeed;
    [SerializeField] float maxHeight;
    [SerializeField] float minHeight;
    [SerializeField] float defaultHeight;
    [SerializeField] float zoomSpeed;

    public float CameraSpeed => cameraSpeed;
    public float MaxHeight => maxHeight;
    public float MinHeight => minHeight;
    public float DefaultHeight => defaultHeight;
    public float ZoomSpeed => zoomSpeed;
}