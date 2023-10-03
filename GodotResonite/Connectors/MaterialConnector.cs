using System;
using System.Collections.Generic;
using System.Linq;
using Elements.Core;
using FrooxEngine;
using Godot;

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

    private static readonly List<StringName> Properties = new();
    private Godot.Shader _shader;
    private FrooxEngine.Shader _targetShader;
    private List<MaterialAction> _actions;
    //private uint _lastVariant;
    private int? _culling;
    private static int _cullIndex = -1;
    private int? _blendingSrc;
    private static int _blendSrcIndex = -1;
    private int? _blendingDst;
    private static int _blendDstIndex = -1;
    private int? _zwrite;
    private static int _zWriteIndex = -1;
    private string _blendingTag;
    public ShaderMaterial Material { get; private set; }

    public new void Initialize(Asset asset)
    {
        base.Initialize(asset);
        Material = new ShaderMaterial();
        _actions = new List<MaterialAction>();
        Process(true);
    }

    private void Process(bool init)
    {
        if (_shader == null) return;
        var refreshShader = false;
        foreach (var action in _actions)
        {
            if (action.Index >= Properties.Count) continue;
            var index = action.Index;
            var property = Properties[action.Index];
            Material.SetShaderParameter(property, action.Value);
            //TODO: this is horrible
            if (index == _cullIndex)
            {
                _culling = (int) action.Value.AsSingle();
                refreshShader = true;
            }
            else if (index == _blendSrcIndex)
            {
                _blendingSrc = (int) action.Value.AsSingle();
                refreshShader = true;
            }
            else if (index == _blendDstIndex)
            {
                _blendingDst = (int) action.Value.AsSingle();
                refreshShader = true;
            }
            else if (index == _zWriteIndex)
            {
                _zwrite = (int) action.Value.AsSingle();
                refreshShader = true;
            }
        }

        _actions.Clear();
        //even though we don't have a real new variant, blending and culling are new variants that need to be
        //accounted for
        if (refreshShader || init)
            _shader = _targetShader.GetRealShader(new VariantData(_targetShader.VariantIndex, _blendingSrc, _blendingDst, _blendingTag, _culling, _zwrite));
        Material.Shader = _shader;
    }

    public override void Unload()
    {
        Material = null;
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
    public void SetMatrix(int property, in float4x4 matrix) => SetParam(property, matrix.ToGodot());

    //todo: i think UV wrapping modes have to be done within the material itself,
    //look into this
    //todo: filtering modes too
    public void SetTexture(int property, ITexture texture) => SetParam(property, texture.GetGodot());

    public void SetDebug(bool debug, string tag)
    {
    }

    public void InitializeProperties(List<MaterialProperty> properties, Action onDone)
    {
        foreach (var property in properties.Where(property => !property.Initialized))
        {
            var name = property.Name;
            if (name.StartsWith("_")) name = name[1..];
            var index = Properties.IndexOf(name);
            if (index == -1)
            {
                property.Initialize(Properties.Count);
                switch (name)
                {
                    case "Cull":
                        _cullIndex = Properties.Count;
                        break;
                    case "SrcBlend":
                        _blendSrcIndex = Properties.Count;
                        break;
                    case "DstBlend":
                        _blendDstIndex = Properties.Count;
                        break;
                    case "ZWrite":
                        _zWriteIndex = Properties.Count;
                        break;
                }
                Properties.Add(name);
            }
            else
            {
                property.Initialize(index);
            }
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
        if (tag == MaterialTag.RenderType) _blendingTag = value;
    }

    public void ApplyChanges(FrooxEngine.Shader shader, AssetIntegrated onDone)
    {
        if (_targetShader != shader)
        {
            _targetShader = shader;
            _shader = _targetShader.GetRealShader(new VariantData(shader.VariantIndex, _blendingSrc, _blendingDst, _blendingTag, _culling, _zwrite));
        }

        Process(false);
        onDone(false); //?????????
        //todo: figure out what the bool for AssetIntegrated does
        Engine.MaterialUpdated();
    }
}