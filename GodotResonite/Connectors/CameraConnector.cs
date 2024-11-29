using System;
using FrooxEngine;
using Godot;
using GodotNeos.Scripts;
using Environment = Godot.Environment;

namespace GodotNeos.Connectors;

public class CameraConnector : ComponentConnector<Camera>, IUpdater
{
    private SubViewport _viewport;
    private ViewportTexture _texture;
    private Camera3D _camera;
    private Environment _environment;
    private RenderTextureConnector _renderTextureConnector;
    private Environment _rootEnvironment;

    public override void Initialize()
    {
        base.Initialize();
        _viewport = new SubViewport();
        _camera = new Camera3D();
        AttachedNode3D.AddChild(_viewport);
        _viewport.AddChild(_camera);
        _viewport.World3D = GodotFrooxEngineRunner.Root.GetWorld3D();
        _texture = _viewport.GetTexture();
        _camera.Environment = new Environment();
        _rootEnvironment = GodotFrooxEngineRunner.Root.GetWorld3D().Environment;
        //UnityCamera.allowHDR = true;
        /*
        if (_layerMask == 0)
        {
            _layerMask = RenderHelper.PUBLIC_RENDER_MASK;
        }
        if (_privateLayerMask == 0)
        {
            _privateLayerMask = RenderHelper.PRIVATE_RENDER_MASK;
        }
        */
        //Owner.World.Render.Connector.RegisterCamera(Owner);
        //GodotFrooxEngineRunner.AddUpdater(this);
    }

    public override void ApplyChanges()
    {
        var proj = Owner.Projection.Value.ToGodot();
        switch (proj)
        {
            case Camera3D.ProjectionType.Perspective:
                _camera.SetPerspective(Owner.FieldOfView, Owner.NearClipping, Owner.FarClipping);
                break;
            case Camera3D.ProjectionType.Orthogonal:
                _camera.SetOrthogonal(Owner.OrthographicSize, Owner.NearClipping, Owner.FarClipping);
                break;
        }

        _camera.Environment.BackgroundMode = Owner.Clear.Value.ToGodot();
        _camera.Environment.BackgroundColor = Owner.ClearColor.Value.ToGodot();
        if (_renderTextureConnector != Owner.RenderTexture?.Asset.Connector)
        {
            if (_renderTextureConnector != null) _renderTextureConnector.Texture = null;
            var con = (RenderTextureConnector) Owner.RenderTexture?.Asset.Connector;
            _renderTextureConnector = con;
        }

        if (_renderTextureConnector != null)
        {
            _renderTextureConnector.Texture = _texture;
            _viewport.Size = _renderTextureConnector.Size.ToGodot();
        }
    }

    public void TickUpdate(float delta)
    {
        //_camera.Environment.Sky = _rootEnvironment.Sky;
    }

    public override void Destroy(bool destroyingWorld)
    {
        if (!destroyingWorld && _viewport != null)
        {
            _viewport.QueueFree();
        }

        _renderTextureConnector.Texture = _texture;
        base.Destroy(destroyingWorld);
    }
}