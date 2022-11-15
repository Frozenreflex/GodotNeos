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
    private static int CullIndex = -1;
    private int? _blendingSrc;
    private static int BlendSrcIndex = -1;
    private int? _blendingDst;
    private static int BlendDstIndex = -1;
    private int? _zwrite;
    private static int ZWriteIndex = -1;
    private string _blendingTag;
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
        var refreshShader = false;
        foreach (var action in _actions)
        {
            if (action.Index >= _properties.Count) continue;
            var index = action.Index;
            var property = _properties[action.Index];
            _material.SetShaderParameter(property, action.Value);
            //TODO: this is horrible
            if (index == CullIndex)
            {
                _culling = (int) action.Value.AsSingle();
                refreshShader = true;
            }
            else if (index == BlendSrcIndex)
            {
                _blendingSrc = (int) action.Value.AsSingle();
                refreshShader = true;
            }
            else if (index == BlendDstIndex)
            {
                _blendingDst = (int) action.Value.AsSingle();
                refreshShader = true;
            }
            else if (index == ZWriteIndex)
            {
                _zwrite = (int) action.Value.AsSingle();
                refreshShader = true;
            }
        }

        _actions.Clear();
        //even though we don't have a real new variant, blending and culling are new variants that need to be
        //accounted for
        if (refreshShader)
            _shader = _targetShader.GetRealShader(new VariantData(_targetShader.VariantIndex, _blendingSrc, _blendingDst, _blendingTag, _culling, _zwrite));
        _material.Shader = _shader;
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
            var index = _properties.IndexOf(name);
            if (index == -1)
            {
                property.Initialize(_properties.Count);
                switch (name)
                {
                    case "Cull":
                        CullIndex = _properties.Count;
                        break;
                    case "SrcBlend":
                        BlendSrcIndex = _properties.Count;
                        break;
                    case "DstBlend":
                        BlendDstIndex = _properties.Count;
                        break;
                    case "ZWrite":
                        ZWriteIndex = _properties.Count;
                        break;
                }
                _properties.Add(name);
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

        Process();
        onDone(false); //?????????
        //todo: figure out what the bool for AssetIntegrated does
        Engine.MaterialUpdated();
    }
}