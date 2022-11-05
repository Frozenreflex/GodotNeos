using System;
using System.Collections.Generic;
using BaseX;
using FrooxEngine;
using Godot;

namespace GodotNeos.Connectors
{
    public class MaterialConnector : AssetConnector, IMaterialConnector
    {
        private string[] _properties;
        private ShaderMaterial _material;
        private Godot.Shader _shader;
        private FrooxEngine.Shader _targetShader;
        
        public void Initialize(Asset asset)
        {
            base.Initialize(asset);
            _material = new ShaderMaterial();
        }
        public override void Unload()
        {
            _material = null;
        }
        private void SetParam(int property, object value)
        {
            /*
            if (_properties != null)
                _material.SetShaderParameter(_properties[property], (Variant)value);
                */
        }
        public void SetFloat(int property, float value) => SetParam(property, value);

        public void SetFloat4(int property, in float4 value)
        {
            //SetParam(property, );
        }
        public void SetFloatArray(int property, List<float> values)
        {
        }
        public void SetFloat4Array(int property, List<float4> values)
        {
        }
        public void SetMatrix(int property, in float4x4 matrix)
        {
        }
        public void SetTexture(int property, ITexture texture) =>
            SetParam(property, ((TextureConnector) texture?.Connector)?.Texture);

        public void SetDebug(bool debug, string tag)
        {
        }
        public void InitializeProperties(List<MaterialProperty> properties, Action onDone)
        {
            if (properties != null)
            {
                _properties = new string[properties.Count];
                for (var index = 0; index < properties.Count; index++)
                {
                    var property = properties[index];
                    if (property.Initialized) continue;
                    property.Initialize(index);
                    var name = property.Name;
                    if (name.StartsWith("_")) name = name.Substring(1);
                    _properties[index] = name;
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
            if (tag == MaterialTag.RenderType)
            {
                
            }
        }
        public void ApplyChanges(FrooxEngine.Shader shader, AssetIntegrated onDone)
        {
            _targetShader = shader;
            _shader = _targetShader.GetRealShader();
        }
    }
}