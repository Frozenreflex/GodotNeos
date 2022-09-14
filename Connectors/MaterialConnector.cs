using System;
using System.Collections.Generic;
using BaseX;
using FrooxEngine;
using Godot;
using Shader = FrooxEngine.Shader;

namespace GodotNeos.Connectors
{
    public class MaterialConnector : AssetConnector, IMaterialConnector
    {
        private string[] _properties;
        private Godot.ShaderMaterial _material;
        private Godot.Shader _shader;
        
        public void Initialize(Asset asset)
        {
        }
        public override void Unload()
        {
        }
        private void SetParam(int property, object value)
        {
            _material.SetShaderParam(_properties[property], value);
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
        public void SetTexture(int property, ITexture texture)
        {
        }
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
        public void ApplyChanges(Shader shader, AssetIntegrated onDone)
        {
        }
    }
}