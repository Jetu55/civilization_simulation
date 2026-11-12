using System;
using UnityEngine;

public class PlayerActions : MonoBehaviour
{
    PlayerGridInteraction playerInteraction;
    CameraMover camMover;
    [Inject] UIInputBlocker inputBlocker;

    void Update()
    {
        bool overUI = inputBlocker != null && inputBlocker.IsPointerOverUI();

        float wheelInput = 0;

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

            wheelInput = Input.mouseScrollDelta.y;
        }

        if (Input.GetKey(KeyCode.W)) camMover.Forward();
        if (Input.GetKey(KeyCode.S)) camMover.Back();
        if (Input.GetKey(KeyCode.A)) camMover.Left();
        if (Input.GetKey(KeyCode.D)) camMover.Right();

        float unscaledDeltaTime = Time.unscaledDeltaTime;
        camMover.Zoom(wheelInput, unscaledDeltaTime);
        camMover.Move(unscaledDeltaTime);
    }

    public void Init(PlayerGridInteraction playerInteraction, CameraMover camMover)
    {
        this.playerInteraction = playerInteraction ?? throw new ArgumentNullException(nameof(playerInteraction));
        this.camMover = camMover ?? throw new ArgumentNullException(nameof(camMover));
    }
}
