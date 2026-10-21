using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class RelationDetailedWidget : ICivUIWidget
{
    public VisualElement ViewRoot { get; }
    readonly ICivilizationIdentifier civilizationIdentifier;
    readonly UIElementPool<Label> labels;
    RelationManager currentRelationManager;

    public RelationDetailedWidget(ICivilizationIdentifier civilizationIdentifier)
    {
        this.civilizationIdentifier = civilizationIdentifier;

        ViewRoot = new VisualElement();

        Label mainTitle = new Label("Relations - Detailed");
        ViewRoot.Add(mainTitle);

        VisualElement listContainer = new VisualElement();
        ViewRoot.Add(listContainer);

        labels = new UIElementPool<Label>(listContainer,
            () =>
            {
                Label label = new Label();
                return label;
            });
    }

    public void Bind(Civilization civ)
    {
        currentRelationManager = civ.RelationManager;
        Refresh();
    }

    public void Refresh()
    {
        if (currentRelationManager == null) return;

        var relations = currentRelationManager.Relations.Values;
        IReadOnlyList<Label> activeLabels = labels.PrepareActiveElements(relations.Count);

        int index = 0;
        foreach(Relation rel in relations)
        {
            Civilization civ = civilizationIdentifier.GetCivilization(rel.TargetId);
            if (civ == null) continue;
            activeLabels[index].text = $"{civ.Name} ({rel.TargetRace.RaceName}): {rel.RelationStatus} ({rel.RelationValue:F0})";
            index++;
        }
    }

    public void Unbind()
    {
        currentRelationManager = null;
    }
}
