using System.Collections.Generic;
using UnityEngine.UIElements;

public class BuildingDetailedWidget : ICivUIWidget
{
    public VisualElement ViewRoot { get; }

    readonly ListView listView;
    readonly List<BuildingEntity> activeBuildingsList = new();
    readonly Label mainTitle;

    BuildingManager currentBuildingManager;
    public BuildingDetailedWidget()
    {
        ViewRoot = new VisualElement();

        mainTitle = new Label("Buildings");
        mainTitle.AddToClassList("h2");
        ViewRoot.Add(mainTitle);

        listView = new ListView
        {
            itemsSource = activeBuildingsList,
            fixedItemHeight = 80,
            selectionType = SelectionType.None,
            makeItem = () => new BuildingRow(),
            bindItem = (element, index) =>
            {
                if (index < 0 || index >= activeBuildingsList.Count) return;

                BuildingRow row = (BuildingRow)element;
                BuildingEntity entity = activeBuildingsList[index];

                row.SetData(entity);
            }
        };
        listView.AddToClassList("list-view");
        ViewRoot.Add(listView);
    }

    public void Bind(Civilization civ)
    {
        currentBuildingManager = civ.BuildingManager;
        Refresh();
    }

    public void Refresh()
    {
        if (currentBuildingManager == null) return;

        activeBuildingsList.Clear();
        foreach(BuildingEntity entity in currentBuildingManager.Buildings)
        {
            activeBuildingsList.Add(entity);
        }
        listView.RefreshItems();
    }

    public void Unbind()
    {
        currentBuildingManager = null;
    }
}
