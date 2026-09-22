using UnityEngine;
using System;

public class BuildingDeteriorationVisualizer : IDisposable
{
    Renderer renderer;
    static MaterialPropertyBlock mpb;
    static readonly int PropertyID = Shader.PropertyToID("_HPRatio");
    readonly BuildingHP hp;

    public BuildingDeteriorationVisualizer(BuildingHP hp)
    {
        this.hp = hp ?? throw new ArgumentNullException(nameof(hp));

        hp.Health.HPChanged += OnHPChanged;

        mpb ??= new MaterialPropertyBlock();

        SetShaderProperty(hp.Health.HP);
    }

    public void AddRenderer(Renderer renderer)
    {
        if (renderer == null) Debug.LogError("Renderer not found on GameObject");
        else this.renderer = renderer;
    }

    void OnHPChanged(float hp)
    {
        if (renderer == null) Debug.LogError("Renderer is null. Call AddRenderer when the Gameobject instantiates");

        SetShaderProperty(hp);
    }

    void SetShaderProperty(float hp)
    {
        float ratio = 1F - Mathf.Clamp01(hp / this.hp.Health.MaxHP);

        renderer.GetPropertyBlock(mpb);
        mpb.SetFloat(PropertyID, ratio);
        renderer.SetPropertyBlock(mpb);
    }

    public void Dispose()
    {
        hp.Health.HPChanged -= OnHPChanged;
    }
}
