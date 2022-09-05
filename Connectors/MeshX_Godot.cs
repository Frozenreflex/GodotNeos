using BaseX;
using Godot;
using Godot.Collections;
using GodotNeos.Scripts;

namespace GodotNeos.Connectors
{
    public static class MeshX_GodotExtensions
    {
        private static int _count;
        public static void ToGodot(this MeshX meshx, ref ArrayMesh mesh)
        {
            var count = mesh.GetSurfaceCount();
            for (var i = 0; i < count; i++) mesh.SurfaceRemove(0);
            var submeshes = meshx.SubmeshCount;
            for (var i = 0; i < submeshes; i++)
            {
                var submesh = meshx.GetSubmesh(i);
                var vertCount = submesh.RawIndicies.Length;
                var meshArray = new Array();
                meshArray.Resize((int) Mesh.ArrayType.Max);
                var verts = new Vector3[vertCount];
                var uv0s = new Vector2[vertCount];
                var uv1s = new Vector2[vertCount];
                var normals = new Vector3[vertCount];
                var indices = new int[vertCount];
                var bones = new int[vertCount * 4];
                var weights = new float[vertCount * 4];
                var tangents = new float[vertCount * 4];
                var colors = new Color[vertCount];
                for (var k = 0; k < vertCount; k++)
                {
                    var index = submesh.RawIndicies[k];
                    var vert = meshx.GetVertex(index);
                    verts[k] = vert.Position.ToGodot();
                    if (meshx.HasUV0s) uv0s[k] = vert.UV0.ToGodot();
                    if (meshx.HasUV1s) uv1s[k] = vert.UV1.ToGodot();
                    if (meshx.HasNormals) normals[k] = vert.Normal.ToGodot();
                    indices[k] = index;
                    if (meshx.HasBoneBindings)
                    {
                        var binding = vert.BoneBinding;
                        for (var j = 0; j < 4; j++)
                        {
                            var offset = k * 4;
                            bones[offset + j] = binding.GetBoneIndex(j);
                            weights[offset + j] = binding.GetWeight(j);
                        }
                    }
                    if (meshx.HasTangents)
                    {
                        var offset = k * 4;
                        var tan = vert.Tangent4;
                        tangents[offset] = tan.x;
                        tangents[offset + 1] = tan.y;
                        tangents[offset + 2] = tan.z;
                        tangents[offset + 3] = tan.w;
                    }
                    if (meshx.HasColors) colors[index] = vert.Color.ToGodot();
                }

                meshArray[(int) Mesh.ArrayType.Vertex] = verts;
                if (meshx.HasNormals) meshArray[(int) Mesh.ArrayType.Normal] = normals;
                if (meshx.HasTangents) meshArray[(int) Mesh.ArrayType.Tangent] = tangents;
                if (meshx.HasColors) meshArray[(int) Mesh.ArrayType.Color] = colors;
                if (meshx.HasUV0s) meshArray[(int) Mesh.ArrayType.TexUv] = uv0s;
                if (meshx.HasUV1s) meshArray[(int) Mesh.ArrayType.TexUv2] = uv1s;
                if (meshx.HasBoneBindings)
                {
                    meshArray[(int) Mesh.ArrayType.Bones] = bones;
                    meshArray[(int) Mesh.ArrayType.Weights] = weights;
                }

                meshArray[(int) Mesh.ArrayType.Index] = indices;
                mesh.AddSurfaceFromArrays(submesh.Topology.ToGodot(), meshArray);
                mesh.SurfaceSetMaterial(i, GodotFrooxEngineRunner.PlaceholderMaterial);
            }
        }
    }
}