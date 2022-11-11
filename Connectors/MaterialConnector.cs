using System;
using System.Collections.Generic;
using System.Linq;
using BaseX;
using FrooxEngine;
using Godot;
using Texture2D = Godot.Texture2D;

namespace GodotNeos.Connectors;

public class MaterialConnector : AssetConnector, IMaterialConnector
{
    private readonly struct MaterialAction
    {
        public readonly int Index;
        public readonly Variant Value;
        public MaterialAction(int i, Variant o)
        {
            Index = i;
            Value = o;
        }
    }

    private static readonly List<StringName> _properties = new();
    private ShaderMaterial _material;
    private Godot.Shader _shader;
    private FrooxEngine.Shader _targetShader;
    private List<MaterialAction> _actions;
    private uint _lastVariant;
    private int? _culling;
    private int? _blending;
    public ShaderMaterial Material => _material;

    public void Initialize(Asset asset)
    {
        base.Initialize(asset);
        _material = new ShaderMaterial();
        _actions = new List<MaterialAction>();
        Process();
    }
    
    private void Process()
    {
        if (_shader == null) return;
        _material.Shader = _shader;
        var refreshShader = false;
        foreach (var action in _actions)
        {
            if (action.Index >= _properties.Count) continue; //todo: wtf?
            var property = _properties[action.Index];
            //GD.Print($"Parameter: {property} Value: {action.Value.ToString()}");
            _material.SetShaderParameter(property, action.Value);
            /*
            if (_targetShader.Metadata.SourceFile.FileName == "Projection360.shader")
                GD.Print($"{property} ({_shader.HasParameter(property)}): {_material.GetShaderParameter(property)}");
                */
            switch (property.ToString())
            {
                case "Cull":
                    _culling = (int)action.Value.AsSingle();
                    refreshShader = true;
                    break;
                case "Blend":
                    _blending = (int)action.Value.AsSingle();
                    refreshShader = true;
                    break;
            }
        }
        _actions.Clear();
        /*
        if (_targetShader.Metadata.SourceFile.FileName == "Projection360.shader")
            GD.Print(RenderingServer.GetShaderParameterList(_shader.GetRid()));
            */

        //even though we don't have a real new variant, blending and culling are new variants that need to be
        //accounted for
        if (refreshShader)
            _shader = _targetShader.GetRealShader(new VariantData(_targetShader.VariantIndex, _blending, _culling));
    }
    public override void Unload()
    {
        _material = null;
    }
    private void SetParam(int property, Variant value)
    {
        _actions.Add(new MaterialAction(property, value));
    }
    public void SetFloat(int property, float value) => SetParam(property, value);

    public void SetFloat4(int property, in float4 value) => SetParam(property, value.ToGodot());

    public void SetFloatArray(int property, List<float> values) =>
        SetParam(property, new Godot.Collections.Array<float>(values));

    public void SetFloat4Array(int property, List<float4> values) => SetParam(property,
        new Godot.Collections.Array<Vector4>(values.Select(i => i.ToGodot())));

    //todo: godot doesnt have a "matrix 4x4" type, but has types that are 4x4 matrices, check if this works
    public void SetMatrix(int property, in float4x4 matrix) => SetParam(property, matrix.ToGodot());
    //todo: i think UV wrapping modes have to be done within the material itself,
    //look into this
    public void SetTexture(int property, ITexture texture)
    {
        SetParam(property, texture.GetGodot());
        /*
        var tex = texture.GetGodot();
        if (tex != null)
        {
            SetParam(property, tex.GetRid());
            return;
        }
        SetParam(property, default);
        */
        //SetParam(property, tex != null ? tex.GetRid() : default);
    }

    public void SetDebug(bool debug, string tag)
    {
        
    }
    public void InitializeProperties(List<MaterialProperty> properties, Action onDone)
    {
        foreach (var property in properties.Where(property => !property.Initialized))
        {
            var name = property.Name;
            if (name.StartsWith("_")) name = name[1..];
            var index = _properties.IndexOf(name);
            property.Initialize(index != -1 ? index : properties.Count);
            if (index == -1) _properties.Add(name);
        }
        onDone();
    }
    public void SetInstancing(bool enabled)
    {
    }
    public void SetRenderQueue(int renderQueue)
    {
        
    }
    public void SetTag(MaterialTag tag, string value)
    {
        //do tags do anything?
        if (tag == MaterialTag.RenderType)
        {
                
        }
    }
    public void ApplyChanges(FrooxEngine.Shader shader, AssetIntegrated onDone)
    {
        if (_targetShader != shader)
        {
            _targetShader = shader;
            _shader = _targetShader.GetRealShader(new VariantData(shader.VariantIndex, _blending, _culling));
        }
        Process();
        _material.Shader = _shader;
        /*
        if (_shader != null && _targetShader != null && _targetShader.Metadata.SourceFile.FileName == "Projection360.shader")
        {
            foreach (var p in _properties)
            {
                GD.Print(p);
                GD.Print(_shader.HasParameter(p));
            }
            
            //GD.Print(RenderingServer.GetShaderParameterList(_shader.GetRid()));
        }
        */
        onDone(false);//?????????
        //todo: figure out what the bool for AssetIntegrated does
        Engine.MaterialUpdated();
    }
}