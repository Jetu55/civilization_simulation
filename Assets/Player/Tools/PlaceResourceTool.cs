public class PlaceResourceTool : IPlayerTool
{
    public string ToolName => $"Resource Placement Tool: {(currentResource == null ? "null" : currentResource.ResourceName)}";
    readonly BiomeResourceCatalog biomeResourceCatalog;
    ResourceDataSO currentResource;

    public PlaceResourceTool(BiomeResourceCatalog biomeResourceCatalog)
    {
        this.biomeResourceCatalog = biomeResourceCatalog;
    }

    public void OnEnter() { }
    public void OnExit()
    {
        currentResource = null;
    }

    public void OnHover(in GridInteractionContext context)
    {
        bool canPlace = CanPlace(in context);
    }

    public void SetUpTool(ResourceDataSO resourceData) => currentResource = resourceData;

    public void OnUse(in GridInteractionContext context)
    {
        if (currentResource == null || !CanPlace(in context)) return;

        ResourceEntity newResource = new ResourceEntity(currentResource, context.GridPosition, context.GridEvents);
        context.GridSystem.PlaceEntity(context.GridPosition.x, context.GridPosition.y, newResource);
    }

    public void OnCancel()
    { 
    }

    bool CanPlace(in GridInteractionContext context)
    {
        if (context.NodeData.GridEntityID != -1 || context.NodeData.Locks > 0 || currentResource == null) return false;

        BiomeDataSO currentBiome = context.GridSystem.GetBiomeData(context.GridPosition.x, context.GridPosition.y);

        return biomeResourceCatalog.IsResourceAllowedOnBiome(currentResource, currentBiome);

        //foreach (var spawn in currentBiome.SpawnableResources)
        //{
        //    if (spawn.Resource == resourceToPlace) return true;
        //}

        //return false;
    }
}