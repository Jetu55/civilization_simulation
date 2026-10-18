using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerActions : MonoBehaviour
{
    PlayerGridInteraction playerInteraction;
    CameraMover camMover;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;
            playerInteraction.HandleClick();
        }
        if (Input.GetKey(KeyCode.W))
        {
            camMover.Forward();
        }
        if (Input.GetKey(KeyCode.S))
        {
            camMover.Back();
        }
        if (Input.GetKey(KeyCode.A))
        {
            camMover.Left();
        }
        if (Input.GetKey(KeyCode.D))
        {
            camMover.Right();
        }
        float wheelInput = Input.mouseScrollDelta.y;
        float unscaledDeltaTime = Time.unscaledDeltaTime;
        camMover.Zoom(wheelInput, unscaledDeltaTime);
        camMover.Move(unscaledDeltaTime);
    }

    public void Init(PlayerGridInteraction playerInteraction, CameraMover camMover)
    {
        if (playerInteraction == null) throw new ArgumentNullException(nameof(playerInteraction));
        if (camMover == null) throw new ArgumentNullException(nameof(camMover));

        this.playerInteraction = playerInteraction;
        this.camMover = camMover;
    }
}
