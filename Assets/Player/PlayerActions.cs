using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerActions : MonoBehaviour
{
    PlayerGridInteraction playerInteraction;
    CameraMover camMover;
    UIInputBlocker inputBlocker;

    void Update()
    {
        bool overUI = inputBlocker != null && inputBlocker.IsPointerOverUI();

        if (!overUI)
        {
            playerInteraction.HandleHover();

            if (Input.GetMouseButtonDown(0))
            {
                playerInteraction.HandleClick();
            }
            else if (Input.GetMouseButtonDown(1))
            {
                playerInteraction.HandleRightClick();
            }
        }

        if (Input.GetKey(KeyCode.W)) camMover.Forward();
        if (Input.GetKey(KeyCode.S)) camMover.Back();
        if (Input.GetKey(KeyCode.A)) camMover.Left();
        if (Input.GetKey(KeyCode.D)) camMover.Right();

        float wheelInput = Input.mouseScrollDelta.y;
        float unscaledDeltaTime = Time.unscaledDeltaTime;
        camMover.Zoom(wheelInput, unscaledDeltaTime);
        camMover.Move(unscaledDeltaTime);
    }

    public void Init(PlayerGridInteraction playerInteraction, CameraMover camMover, UIInputBlocker inputBlocker)
    {
        this.playerInteraction = playerInteraction ?? throw new ArgumentNullException(nameof(playerInteraction));
        this.camMover = camMover ?? throw new ArgumentNullException(nameof(camMover));
        this.inputBlocker = inputBlocker ?? throw new ArgumentNullException(nameof(inputBlocker));
    }
}
