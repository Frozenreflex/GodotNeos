using System;
using BaseX;
using FrooxEngine;
using Godot;
using Mesh = Godot.Mesh;
using Shader = Godot.Shader;

namespace GodotNeos.Connectors
{
    public static class Helpers
    {
        public static ArrayMesh GetGodot(this FrooxEngine.Mesh mesh) => ((MeshConnector) mesh?.Connector)?.Mesh;
        /*
        public static Material GetGodot(this FrooxEngine.Material material, Material nullMaterial)
        {
            if (material == null)
            {
                return nullMaterial;
            }
            return ((MaterialConnector)material.Connector).UnityMaterial ?? nullMaterial;
        }
        */
        public static GeometryInstance3D.ShadowCastingSetting ToGodot(this ShadowCastMode mode)
        {
            return mode switch
            {
                ShadowCastMode.Off => GeometryInstance3D.ShadowCastingSetting.Off,
                ShadowCastMode.On => GeometryInstance3D.ShadowCastingSetting.On,
                ShadowCastMode.ShadowOnly => GeometryInstance3D.ShadowCastingSetting.ShadowsOnly,
                ShadowCastMode.DoubleSided => GeometryInstance3D.ShadowCastingSetting.DoubleSided,
                _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null)
            };
        }
        public static Mesh.PrimitiveType ToGodot(this SubmeshTopology topology)
        {
            return topology switch
            {
                SubmeshTopology.Points => Mesh.PrimitiveType.Points,
                SubmeshTopology.Triangles => Mesh.PrimitiveType.Triangles,
                _ => throw new ArgumentException("Unsupported Topology")
            };
        }

        public static Shader GetRealShader(this FrooxEngine.Shader shader)
        {
            //TODO: get actual shader
            return null;
        }
    }
}