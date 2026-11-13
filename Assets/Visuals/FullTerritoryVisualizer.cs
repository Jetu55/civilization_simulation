using UnityEngine;

public class FullTerritoryVisualizer : TerritoryVisualizerBase
{
    protected override void OnTerritoryChanged(ITerritory territory, Color color, byte civId)
    {
        int territoryRadius = territory.TerritoryRadius;
        int territoryPosX = territory.Position.x;
        int territoryPosY = territory.Position.y;

        byte r = (byte)Mathf.RoundToInt(Mathf.Clamp01(color.r) * 255f);
        byte g = (byte)Mathf.RoundToInt(Mathf.Clamp01(color.g) * 255f);
        byte b = (byte)Mathf.RoundToInt(Mathf.Clamp01(color.b) * 255f);
        Color32 civColor32 = new Color32(r, g, b, opacity);
        Color32 transparent = new Color32(0, 0, 0, 0);

        int minX = Mathf.Max(territoryPosX - territoryRadius, 0);
        int minY = Mathf.Max(territoryPosY - territoryRadius, 0);

        int maxX = Mathf.Min(territoryPosX + territory.Width + territoryRadius, width - 1);
        int maxY = Mathf.Min(territoryPosY + territory.Height + territoryRadius, height - 1);

        for (int i = minX; i <= maxX; i++)
        {
            for (int j = minY; j <= maxY; j++)
            {
                byte currentOwner = gridSystem.GetNode(i, j).OwnerID;

                if (currentOwner == civId) ApplyColor(i, j, civColor32);
                else if (currentOwner == 0) ApplyColor(i, j, transparent);
            }
        }
    }

    protected override void InitializeMapTexture() => InitializeWithTransparentMapTexture();
}
