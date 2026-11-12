using System;
using System.Collections.Generic;

public class ResourceToolPanel : ContentPanelBase
{
    public ResourceToolPanel(UIEvents uiEvents, BiomeResourceCatalog catalog)
    {
        var enums = Enum.GetValues(typeof(ResourceGroup));

        int count = 0;
        foreach(ResourceGroup group in enums)
        {
            IReadOnlyList<ResourceDataSO> resources = catalog.GetAllResourcesInGroup(group);
            if (resources != null && resources.Count > 0) count++;
        }

        GridContainer resourceGroupContainer = new GridContainer(count);
        Add(resourceGroupContainer);
        resourceGroupContainer.AddToClassList("resource-group-container");

        foreach(ResourceGroup group in enums)
        {
            IReadOnlyList<ResourceDataSO> resources = catalog.GetAllResourcesInGroup(group);
            if (resources == null || resources.Count <= 0) continue;
            GridContainer resourceContainer = new GridContainer((resources.Count+1)/2);
            resourceGroupContainer.Add(resourceContainer);

            foreach(ResourceDataSO so in resources)
            {
                IconButton button = new IconButton(so.Icon, so.ResourceName, () =>
                {
                    uiEvents.ButtonActions.InvokeResourcePlacementSelected(so);
                });

                resourceContainer.Add(button);
            }
        }
    }

    protected override void OnHide() { }

    protected override void OnShow() { }
}
