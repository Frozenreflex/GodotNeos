using System;
using System.Collections.Generic;
using BaseX;
using FrooxEngine;
using Godot;
using GodotNeos.Scripts;
using Environment = Godot.Environment;
using Material = Godot.Material;
using Mesh = Godot.Mesh;
using Shader = Godot.Shader;

namespace GodotNeos.Connectors;

public enum RenderLayers
{
    //TODO
}

public static class Helpers
{
    private static Dictionary<string, Shader> shaderMapping = new()
    {
        {"StandardNeos.shader", GodotFrooxEngineRunner.ShaderMap[0]},
        {"Refract.shader", GodotFrooxEngineRunner.ShaderMap[1]},
        {"NeosUnlit.shader", GodotFrooxEngineRunner.ShaderMap[2]},
    };

    public static ArrayMesh GetGodot(this FrooxEngine.Mesh mesh) => ((MeshConnector) mesh?.Connector)?.Mesh;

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

    public static Camera3D.ProjectionType ToGodot(this CameraProjection projection)
    {
        return projection switch
        {
            CameraProjection.Perspective => Camera3D.ProjectionType.Perspective,
            CameraProjection.Orthographic => Camera3D.ProjectionType.Orthogonal,
            _ => throw new ArgumentException("Unsupported Projection")
        };
    }

    public static Environment.BGMode ToGodot(this CameraClearMode mode)
    {
        return mode switch
        {
            CameraClearMode.Skybox => Environment.BGMode.Sky,
            CameraClearMode.Color => Environment.BGMode.Color,
            CameraClearMode.Depth => Environment.BGMode.Canvas,
            CameraClearMode.Nothing => Environment.BGMode.Keep,
            _ => throw new ArgumentException("Unsupported Mode")
        };
    }

    public static Texture GetGodot(this ITexture texture) => ((IGodotTexture) texture?.Connector)?.Texture;

    public static Material GetGodot(this FrooxEngine.Material material, Material nullMat) =>
        ((MaterialConnector) material.Connector).Material ?? nullMat;

    public static Shader GetRealShader(this FrooxEngine.Shader shader, VariantData extra)
    {
        return ShaderVariantManager.GetShader(shader, extra);
    }

    public static float3 FilterScale(this float3 scale) => MathX.MinComponent(in scale) > 1E-08 ? scale : float3.One;
}