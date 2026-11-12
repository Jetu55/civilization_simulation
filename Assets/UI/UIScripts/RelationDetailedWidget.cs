using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class RelationDetailedWidget : ICivUIWidget
{
    public VisualElement ViewRoot { get; }

    readonly ListView listView;
    readonly List<Relation> activeRelationsList = new();

    readonly Label mainTitle;
    RelationManager currentRelationManager;
    MilitaryManager currentMilitaryManager;

    public RelationDetailedWidget(ICivilizationIdentifier civilizationIdentifier)
    {
        ViewRoot = new VisualElement();

        mainTitle = new Label("Relations - Detailed");
        mainTitle.AddToClassList("h2");
        ViewRoot.Add(mainTitle);

        listView = new ListView
        {
            itemsSource = activeRelationsList,
            fixedItemHeight = 80,
            selectionType = SelectionType.None,
            makeItem = () => new RelationRow(),
            bindItem = (element, index) =>
            {
                if (index < 0 || index >= activeRelationsList.Count) return;

                RelationRow row = (RelationRow)element;
                Relation relation = activeRelationsList[index];

                bool isInWar = currentMilitaryManager.CivilizationsInWar.ContainsKey(relation.TargetId);
                
                row.SetData(
                    relation,
                    civilizationIdentifier.GetCivilization(relation.TargetId).Name,
                    isInWar
                    );
            }
        };
        listView.AddToClassList("list-view");
        ViewRoot.Add(listView);
    }

    public void Bind(Civilization civ)
    {
        currentRelationManager = civ.RelationManager;
        currentMilitaryManager = civ.MilitaryManager;
        mainTitle.style.color = civ.Data.CivColor;
        Refresh();
    }

    public void Refresh()
    {
        if (currentRelationManager == null) return;

        activeRelationsList.Clear();
        foreach(Relation rel in currentRelationManager.Relations.Values)
        {
            activeRelationsList.Add(rel);
        }
        listView.RefreshItems();
    }

    public void Unbind()
    {
        currentRelationManager = null;
        currentMilitaryManager = null;
        activeRelationsList.Clear();
        listView.RefreshItems();
    }
}
