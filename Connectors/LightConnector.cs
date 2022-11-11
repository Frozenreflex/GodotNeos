using System;
using BaseX;
using FrooxEngine;
using Godot;
using Texture2D = Godot.Texture2D;

namespace GodotNeos.Connectors;

public class LightConnector : ComponentConnector<Light>
{
    private Light3D _light;
    private LightType _type = (LightType) (-1);
    public override void Initialize()
    {
        base.Initialize();
        SetLight(Owner.LightType);
    }

    public override void ApplyChanges()
    {
        SetLight(Owner.LightType);
    }
    private void SetLight(LightType type)
    {
        
        if (_type != type)
        {
            _light?.QueueFree();
            _type = type;
            _light = type switch
            {
                LightType.Point => new OmniLight3D(),
                LightType.Directional => new DirectionalLight3D(),
                LightType.Spot => new SpotLight3D(),
                //_ => _light
            };
            AttachedNode3D.AddChild(_light);
        }
        _light.Visible = Owner.Enabled;
        _light.ShadowEnabled = Owner.ShadowType.Value != ShadowType.None;
        _light.ShadowBlur = Owner.ShadowType.Value == ShadowType.Soft ? 0.5f : 0; //todo: tweak
        _light.DistanceFadeShadow = Owner.ShadowNearPlane; //todo: verify
        _light.ShadowOpacity = MathX.Clamp01(MathX.FilterInvalid(Owner.ShadowStrength.Value));; //todo: verify
        _light.DistanceFadeLength = Owner.Range; //todo: verify
        _light.LightEnergy = MathX.Clamp(MathX.FilterInvalid(Owner.Intensity.Value), -1024f, 1024f); //todo:verify
        _light.LightColor = MathX.Clamp(MathX.FilterInvalid(Owner.Color.Value), -64, 64).ToGodot().ToColor();
        switch (_light)
        {
            case SpotLight3D spotlight:
                spotlight.SpotAngle = MathX.Clamp(MathX.FilterInvalid(Owner.SpotAngle.Value), 0, 180);
                spotlight.LightProjector = Owner.Cookie?.Target != null ? 
                    Owner.Cookie?.Asset?.GetGodot() as Texture2D : 
                    null;
                break;
            case DirectionalLight3D directional:
                directional.LightProjector = Owner.Cookie?.Target != null ? 
                    Owner.Cookie?.Asset?.GetGodot() as Texture2D : 
                    null;
                break;
        }
    }
    public override void Destroy(bool destroyingWorld)
    {
        _light?.QueueFree();
        base.Destroy(destroyingWorld);
    }
}