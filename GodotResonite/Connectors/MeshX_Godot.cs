using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Elements.Core;
using Elements.Assets;
using Godot;
using GodotNeos.Scripts;
using Array = Godot.Collections.Array;

namespace GodotNeos.Connectors;

public static class MeshX_GodotExtensions
{
    private static int _temp = 0;

    public static void ToGodot(this MeshX meshx, ref ArrayMesh mesh, ref List<Transform3D> bindPoses)
    {
        //TODO: blendshapes
        mesh.ClearSurfaces();
        var submeshes = meshx.SubmeshCount;
        for (var i = 0; i < submeshes; i++)
        {
            var submesh = meshx.GetSubmesh(i);
            var meshArray = new Array();
            meshArray.Resize((int) Mesh.ArrayType.Max);
            if (submesh is TriangleSubmesh triangles)
            {
                var vertCount = triangles.IndicieCount;
                var pos = new Vector3[vertCount];
                var uv0s = new Vector2[vertCount];
                var uv1s = new Vector2[vertCount];
                var normals = new Vector3[vertCount];
                //var indices = new int[vertCount];
                var bones = new int[vertCount * 4];
                var weights = new float[vertCount * 4];
                var tangents = new float[vertCount * 4];
                var colors = new Color[vertCount];
                var index = 0;
                for (var tri = 0; tri < triangles.Count; tri++)
                {
                    var triangle = triangles.GetTriangle(tri);
                    for (var vertex = 0; vertex < 3; vertex++)
                    {
                        var vert = triangle.GetVertex(vertex);
                        pos[index] = vert.Position.ToGodotPosition();
                        //indices[index] = vert.Index;
                        if (meshx.HasUV0s) uv0s[index] = vert.UV0.ToGodot();
                        if (meshx.HasUV1s) uv1s[index] = vert.UV0.ToGodot();
                        if (meshx.HasNormals)
                            normals[index] = vert.Normal.ToGodotPosition(); //TODO: investigate
                        if (meshx.HasBoneBindings)
                        {
                            var binding = vert.BoneBinding;
                            for (var j = 0; j < 4; j++)
                            {
                                var offset = index * 4;
                                bones[offset + j] = binding.GetBoneIndex(j);
                                weights[offset + j] = binding.GetWeight(j);
                            }
                        }

                        if (meshx.HasTangents)
                        {
                            var offset = index * 4;
                            var tan = vert.Tangent4;
                            tangents[offset] = tan.x;
                            tangents[offset + 1] = tan.y;
                            tangents[offset + 2] = tan.z;
                            tangents[offset + 3] = tan.w;
                        }

                        if (meshx.HasColors) colors[index] = vert.Color.ToGodot();
                        index++;
                    }
                }

                meshArray[(int) Mesh.ArrayType.Vertex] = pos.AsSpan();
                if (meshx.HasNormals) meshArray[(int) Mesh.ArrayType.Normal] = normals.AsSpan();
                if (meshx.HasTangents) meshArray[(int) Mesh.ArrayType.Tangent] = tangents.AsSpan();
                if (meshx.HasColors) meshArray[(int) Mesh.ArrayType.Color] = colors.AsSpan();
                if (meshx.HasUV0s) meshArray[(int) Mesh.ArrayType.TexUV] = uv0s.AsSpan();
                if (meshx.HasUV1s) meshArray[(int) Mesh.ArrayType.TexUV2] = uv1s.AsSpan();
                if (meshx.HasBoneBindings)
                {
                    meshArray[(int) Mesh.ArrayType.Bones] = bones.AsSpan();
                    meshArray[(int) Mesh.ArrayType.Weights] = weights.AsSpan();
                }
            }

            var flags = Mesh.ArrayFormat.FormatVertex;
            if (meshx.HasNormals) flags |= Mesh.ArrayFormat.FormatNormal;
            if (meshx.HasTangents) flags |= Mesh.ArrayFormat.FormatTangent;
            if (meshx.HasColors) flags |= Mesh.ArrayFormat.FormatColor;
            if (meshx.HasBoneBindings) flags |= Mesh.ArrayFormat.FormatBones & Mesh.ArrayFormat.FormatWeights;
            if (meshx.HasUV0s) flags |= Mesh.ArrayFormat.FormatTexUV;
            if (meshx.HasUV1s) flags |= Mesh.ArrayFormat.FormatTexUV2;

            mesh.AddSurfaceFromArrays(submesh.Topology.ToGodot(), meshArray, flags: flags);
            //mesh.CallDeferred("surface_set_material", i, GodotFrooxEngineRunner.PlaceholderMaterial);
            //mesh.SurfaceSetMaterial(i, GodotFrooxEngineRunner.PlaceholderMaterial);
        }

        //ResourceSaver.Save(mesh, Path.Combine(System.Environment.CurrentDirectory, "temp", _temp + ".tres"));
        _temp++;

        bindPoses.Clear();
        if (!meshx.HasBoneBindings) return;
        var boneList = meshx.Bones.ToList();
        //??????????????????????????????????????????????????????????
        foreach (var t in boneList)
        {
            var bindPose = t.BindPose;
            var row0 = bindPose.Row0;
            var row1 = bindPose.Row1;
            var row2 = bindPose.Row2;
            var basis = new Basis
            {
                X = new Vector3(row0.x, row1.x, row2.x),
                Y = new Vector3(row0.y, row1.y, row2.y),
                Z = new Vector3(row0.z, row1.z, row2.z),
            };
            var origin = new Vector3(row0.w, row1.w, row2.w);
            var trans = new Transform3D(basis, origin);
            bindPoses.Add(trans);
        }
    }
}