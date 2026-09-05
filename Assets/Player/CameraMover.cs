using UnityEngine;
using System;

public class CameraMover
{
    readonly GameEvents gameEvents;
    readonly Camera cam;
    readonly Transform camTransform;
    readonly ControlsSettings settings;
    readonly float worldWidth;
    readonly float worldHeight;

    Vector3 camPos;

    Vector3 movementDir;

    float camSpeedHeightMultiplier;

    float _height;
    float Height
    {
        get => _height;
        set
        {
            if(_height != value)
            {
                _height = Mathf.Clamp(value, settings.MinHeight, settings.MaxHeight);
                camSpeedHeightMultiplier = Mathf.InverseLerp(settings.MinHeight, settings.MaxHeight, _height) * 0.8f + 0.2f;
                CalcCamPos();
            }
        }
    }

    public CameraMover(Camera camera, ControlsSettings settings, GameEvents gameEvents, float worldWidth, float worldHeight)
    {
        cam = camera != null ? camera : throw new ArgumentNullException(nameof(camera));
        this.settings = settings != null ? settings : throw new ArgumentNullException(nameof(settings));
        this.gameEvents = gameEvents ?? throw new ArgumentNullException(nameof(gameEvents));

        camTransform = camera.transform;
        camTransform.position = new Vector3(0.1f, 0.1f, 0.1f);

        this.worldWidth = worldWidth;
        this.worldHeight = worldHeight;

        Height = settings.DefaultHeight;

        camPos = camTransform.position;
        camPos.y = Height;
        camTransform.position = camPos;
    }

    public void Zoom(float input, float deltaTime)
    {
        if(input < 0)
        {
            float movement = -deltaTime * settings.ZoomSpeed;
            Height += movement;
        }
        else if (input > 0)
        {
            float movement = deltaTime * settings.ZoomSpeed;
            Height += movement;
        }
    }

    public void Forward() => movementDir.z += 1;

    public void Back() => movementDir.z -= 1;

    public void Left() => movementDir.x -= 1;

    public void Right() => movementDir.x += 1;

    public void Move(float deltaTime)
    {
        if (movementDir == Vector3.zero) return;
        camPos += settings.CameraSpeed * camSpeedHeightMultiplier * deltaTime * movementDir.normalized;
        CalcCamPos();
        movementDir = Vector3.zero;
    }

    void CalcCamPos()
    {
        camPos.x = Mathf.Clamp(camPos.x, 0, worldWidth);
        camPos.z = Mathf.Clamp(camPos.z, 0, worldHeight);

        float x = camPos.x;
        float y = Height;
        float z = camPos.z - Height;

        camTransform.position = new Vector3(x, y, z);
        if (Height < 50)
        {
            gameEvents.InvokeCameraPositionChanged(CameraPosition.CLOSE);
        }
        else if (Height < 300)
        {
            gameEvents.InvokeCameraPositionChanged(CameraPosition.MEDIUM);
        }
        else
        {
            gameEvents.InvokeCameraPositionChanged(CameraPosition.FAR);
        }
    }
}
