using System;
using UnityEngine;

public class PlayerGridInteraction
{
    GridSystem gridSystem;
    ILogger logger;
    float gridSize;
    Transform selectionHighlight;
    SelectionUIController selectionUIController;

    public PlayerGridInteraction(GridSystem gridSystem, ILogger logger, float gridSize, Transform selectionHighlight, SelectionUIController selectionUIController)
    {
        if (gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));
        if (logger == null) throw new ArgumentNullException(nameof(logger));

        this.gridSystem = gridSystem;
        this.logger = logger;
        this.gridSize = gridSize;
        this.selectionHighlight = selectionHighlight;
        this.selectionUIController = selectionUIController;
    }

    public void HandleClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            selectionHighlight.transform.position = new Vector3((int)hit.point.x * gridSize, 0.05f, (int)hit.point.z * gridSize);
            logger.Log(gridSystem.ToString((int)(hit.point.x * gridSize), (int)(hit.point.z * gridSize)));
            if(gridSystem.TryGetUI((int)(hit.point.x * gridSize), (int)(hit.point.z * gridSize), out IUIDisplayCollection ui))
            {
                selectionUIController.ShowEntityInfo(ui);
            }
        }
    }

    //public void HandleClick()
    //{
    //    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
    //    if(Physics.Raycast(ray, out RaycastHit hit))
    //    {
    //        GridNode node = gridSystem.GetNodeFromWorldPosition(hit.point);
    //        if (node == null) return;
    //        logger.Log(node.ToString());
    //        selectionHighlight.transform.position = new Vector3(node.X * gridSize, 0.05f, node.Z * gridSize);
    //    }
    //}
}
