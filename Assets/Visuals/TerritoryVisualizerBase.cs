using System;
using UnityEngine;
using UnityEngine.Rendering;

public abstract class TerritoryVisualizerBase : MonoBehaviour
{
    [Range(0, 255)]
    [SerializeField] protected byte opacity;
    [SerializeField] float heightOffset;
    [SerializeField] Shader urpUnlitShader;

    [Inject] GameEvents gameEvents;
    Texture2D territoryMap;
    Material territoryMaterial;
    GameObject overlayPanel;

    protected int width;
    protected int height;
    protected GridSystem gridSystem;

    public void Init(int width, int height, GridSystem gridSystem)
    {
        this.width = width;
        this.height = height;
        this.gridSystem = gridSystem ?? throw new ArgumentNullException(nameof(gridSystem));

        CreateTexture();
        CreateMaterial();
        CreatePanel();

        gameEvents.TerritoryChanged += OnTerritoryChangedBase;
    }

    void OnDestroy()
    {
        gameEvents.TerritoryChanged -= OnTerritoryChanged;

        if (territoryMap != null) Destroy(territoryMap);
        if (territoryMaterial != null) Destroy(territoryMaterial);
        if (overlayPanel != null) Destroy(overlayPanel);
    }

    public void SwitchVisibility() => overlayPanel.SetActive(!overlayPanel.activeSelf);

    protected void ApplyColor(int x, int y, Color32 color)
    {
        if (x < 0 || x >= width || y < 0 || y >= height) return;

        territoryMap.SetPixel(x, y, color);
    }

    protected void InitializeWithTransparentMapTexture()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                ApplyColor(i, j, new Color32(0, 0, 0, 0));
            }
        }
    }

    void CreateTexture()
    {
        territoryMap = new Texture2D(width, height, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

        InitializeMapTexture();
        territoryMap.Apply();
    }

    void CreateMaterial()
    {
        territoryMaterial = new Material(urpUnlitShader);
        territoryMaterial.SetTexture("_BaseMap", territoryMap);
        territoryMaterial.SetColor("_BaseColor", Color.white);

        territoryMaterial.SetFloat("_Surface", 1f);
        territoryMaterial.SetFloat("_Blend", 0f);
        territoryMaterial.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        territoryMaterial.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        territoryMaterial.SetInt("_ZWrite", 0);
        territoryMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        territoryMaterial.renderQueue = (int)RenderQueue.Transparent;
    }

    void CreatePanel()
    {
        overlayPanel = GameObject.CreatePrimitive(PrimitiveType.Quad);
        overlayPanel.name = "TerritoryOverlayPanel";
        overlayPanel.transform.SetParent(transform, false);

        overlayPanel.transform.SetPositionAndRotation(
            new Vector3(width * 0.5f, heightOffset, height * 0.5f),
            Quaternion.Euler(90f, 0f, 0f));
        overlayPanel.transform.localScale = new Vector3(width, height, 1f);

        Destroy(overlayPanel.GetComponent<Collider>());

        MeshRenderer meshRenderer = overlayPanel.GetComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = territoryMaterial;
        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
    }

    void OnTerritoryChangedBase(ITerritory territory, Color color, byte civId)
    {
        OnTerritoryChanged(territory, color, civId);
        territoryMap.Apply();
    }

    protected abstract void InitializeMapTexture();
    protected abstract void OnTerritoryChanged(ITerritory territory, Color color, byte civId);
}
