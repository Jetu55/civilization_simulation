using UnityEngine;
using System;

public class CameraMover
{
    readonly Camera cam;
    readonly Transform camTransform;
    readonly ILogger logger;
    readonly ControlsSettings settings;

    Vector3 movementDir;

    float camSpeedFovMultiplier;

    float _fov;
    float FOV 
    {
        get => _fov;
        set 
        {
            _fov = Mathf.Clamp(value, settings.MinFov, settings.MaxFov);
            cam.fieldOfView = _fov;
            camSpeedFovMultiplier = Mathf.Sqrt(_fov);
        }
    }

    public CameraMover(ILogger logger, Camera camera, ControlsSettings settings)
    {
        if(logger == null) throw new ArgumentNullException(nameof(logger));
        if (camera == null) throw new ArgumentNullException(nameof(camera));
        if (settings == null) throw new ArgumentNullException(nameof(settings));

        this.logger = logger;
        this.cam = camera;
        this.settings = settings;
        FOV = settings.DefaultFov;
        camTransform = camera.transform;
    }

    //public void Zoom(float input, float deltaTime)
    //{
    //    if (input < 0)
    //    {
    //        FOV -= settings.FovSpeed * deltaTime;
    //    }
    //    else if (input > 0)
    //    {
    //        FOV += settings.FovSpeed * deltaTime;
    //    }
    //}

    public void Zoom(float input, float deltaTime)
    {
        if(input < 0)
        {
            camTransform.position -= new Vector3(0, 3, -3) * (deltaTime * settings.FovSpeed);
        }
        else if (input > 0)
        {
            camTransform.position += new Vector3(0, 3, -3) * (deltaTime * settings.FovSpeed);
        }
    }

    public void Forward() => movementDir.z += 1;

    public void Back() => movementDir.z -= 1;

    public void Left() => movementDir.x -= 1;

    public void Right() => movementDir.x += 1;

    public void Move(float deltaTime)
    {
        if (movementDir == Vector3.zero) return;
        cam.transform.position += settings.CameraSpeed * camSpeedFovMultiplier * deltaTime * movementDir.normalized;
        movementDir = Vector3.zero;
    }
}
