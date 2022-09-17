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
            switch (mode)
            {
                case ShadowCastMode.Off:
                    return GeometryInstance3D.ShadowCastingSetting.Off;
                case ShadowCastMode.On:
                    return GeometryInstance3D.ShadowCastingSetting.On;
                case ShadowCastMode.ShadowOnly:
                    return GeometryInstance3D.ShadowCastingSetting.ShadowsOnly;
                case ShadowCastMode.DoubleSided:
                    return GeometryInstance3D.ShadowCastingSetting.DoubleSided;
                default:
                    throw new ArgumentOutOfRangeException(nameof(mode), mode, null);
            }
        }
        public static Mesh.PrimitiveType ToGodot(this SubmeshTopology topology)
        {
            switch (topology)
            {
                case SubmeshTopology.Points:
                    return Mesh.PrimitiveType.Points;
                case SubmeshTopology.Triangles:
                    return Mesh.PrimitiveType.Triangles;
                default:
                    throw new ArgumentException("Unsupported Topology");
            }
        }

        public static Shader GetRealShader(this FrooxEngine.Shader shader)
        {
            return null;
        }
    }
}