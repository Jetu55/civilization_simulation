public class PlaceResourceTool : IPlayerTool
{
    readonly ResourceDataSO resourceToPlace;
    readonly GridEvents gridEvents;
    readonly BiomeResourceCatalog biomeResourceCatalog;

    public PlaceResourceTool(ResourceDataSO resourceToPlace, GridEvents gridEvents, BiomeResourceCatalog biomeResourceCatalog)
    {
        this.resourceToPlace = resourceToPlace;
        this.gridEvents = gridEvents;
        this.biomeResourceCatalog = biomeResourceCatalog;
    }

    public void OnEnter() { }
    public void OnExit() { }

    public void OnHover(in GridInteractionContext context)
    {
        bool canPlace = CanPlace(in context);
    }

    public void OnUse(in GridInteractionContext context)
    {
        if (!CanPlace(in context)) return;

        ResourceEntity newResource = new ResourceEntity(resourceToPlace, context.GridPosition, gridEvents);
        context.GridSystem.AddEntity(context.GridPosition.x, context.GridPosition.y, newResource);
    }

    public void OnCancel()
    { //TODO visszaváltás inpectorMódba
    }

    private bool CanPlace(in GridInteractionContext context)
    {
        if (context.NodeData.GridEntityID != -1 || context.NodeData.Locks > 0) return false;

        BiomeDataSO currentBiome = context.GridSystem.GetBiomeData(context.GridPosition.x, context.GridPosition.y);

        return biomeResourceCatalog.IsResourceAllowedOnBiome(resourceToPlace, currentBiome);

        //foreach (var spawn in currentBiome.SpawnableResources)
        //{
        //    if (spawn.Resource == resourceToPlace) return true;
        //}

        //return false;
    }
}