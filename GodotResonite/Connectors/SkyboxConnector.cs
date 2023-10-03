using FrooxEngine;
using Godot;
using GodotNeos.Scripts;

namespace GodotNeos.Connectors;

public class SkyboxConnector : ComponentConnector<Skybox>
{
    public override void ApplyChanges()
    {
        if (!Owner.ActiveSkybox || World.Focus != World.WorldFocus.Focused) return;
        var asset = Owner.Material.Asset;
        var mat = asset?.GetGodot(null);
        GodotFrooxEngineRunner.Sky.SetSurfaceOverrideMaterial(0, mat);
    }
}