using System.Collections.Generic;
using System.Linq;
using Elements.Core;
using Godot;
using GodotNeos.Scripts;

namespace GodotNeos.Connectors;

public static class ShaderVariantManager
{
    private static readonly Dictionary<string, ShaderData> _shaders = new();
    private static List<string> _invalid = new();

    public static Shader GetShader(FrooxEngine.Shader input, VariantData extra)
    {
        if (input == null) return GodotFrooxEngineRunner.PlaceholderShader;
        var name = input.Metadata.SourceFile.FileName;
        var res = _shaders.TryGetValue(name, out var dict);
        if (!res)
        {
            var fileName = $"res://Materials/Shaders/{name.Replace(".shader", ".gdshader")}";
            if (ResourceLoader.Exists(fileName))
            {
                var b = ResourceLoader.Load(fileName) as Shader;
                dict = new ShaderData(b);
                _shaders.Add(name, dict);
            }
        }

        if (dict != null) return dict.GetVariant(input, extra);
        if (!_invalid.Contains(name))
        {
            UniLog.Log("Shader not implemented: " + name);
            _invalid.Add(name);
        }
        return GodotFrooxEngineRunner.PlaceholderShader;
    }
}

internal class ShaderData
{
    public Shader Base;
    public Dictionary<VariantData, Shader> Variants = new();

    public ShaderData(Shader b)
    {
        Base = b;
    }

    public Shader GetVariant(FrooxEngine.Shader input, VariantData extra)
    {
        if (Variants.TryGetValue(extra, out var o)) return o;
        o = GenerateVariant(input, extra);
        Variants.Add(extra, o);
        return o;
    }

    private Shader GenerateVariant(FrooxEngine.Shader input, VariantData extra)
    {
        var b = "shader_type spatial;\n";
        foreach (var group in input.Metadata.VariantGroups)
        {
            var index = input.Metadata.GetVariantIndex(group);
            //var value = extra.Variant & index;
            foreach (var keyword in group)
            {
                if (keyword == "_") continue;
                var keywordIndex = input.Metadata.GetKeywordIndex(keyword);
                if (keywordIndex < 0) continue;
                if ((extra.Variant & (uint) (1 << keywordIndex)) == 0) continue;
                b += $"#define {keyword}\n";
                break;
            }
        }
        if (extra.Culling.HasValue) b += $"#define GODOTCULL {extra.Culling.Value}\n";
        var blend = extra.Blending();
        if (blend.HasValue) b += $"#define GODOTBLEND {blend.Value}\n";
        if (extra.ZWrite.HasValue) b += $"#define GODOTZWRITE {extra.ZWrite.Value}\n";
        b += Base.Code.Replace("shader_type spatial;", "");
        var s = new Shader();
        s.Code = b;
        if (input.Metadata.SourceFile.FileName.Contains("NeosTextUnlit"))
        {
            GD.Print(b);
        }
        return s;
    }
}

public struct VariantData
{
    public uint Variant;
    public string BlendingTag;
    public int? BlendingSrc;
    public int? BlendingDst;
    public int? Culling;
    public int? ZWrite;

    public VariantData(uint? v, int? bs = null, int? bd = null, string bt = null, int? c = null, int? zw = null)
    {
        Variant = v ?? 0;
        BlendingTag = bt;
        BlendingSrc = bs;
        BlendingDst = bd;
        Culling = c;
        ZWrite = zw;
    }

    public int? Blending()
    {
        //we aren't blending
        if (!BlendingSrc.HasValue || !BlendingDst.HasValue || BlendingTag == null) return null;
        //rider created this delightfully horrible nested switch statement lmao
        switch (BlendingSrc)
        {
            case 1:
                switch (BlendingDst)
                {
                    case 1:
                        switch (BlendingTag)
                        {
                            case "Opaque":
                                return 0; //Opaque
                            case "TransparentCutout":
                                return 1; //Cutout
                            case "Transparent":
                                return 4; //Additive
                        }
                        break;
                    case 10:
                        return 3; //Transparent
                }
                break;
            case 5 when BlendingDst == 10:
                return 2; //Alpha
            case 2 when BlendingDst == 0:
                return 5; //Multiply
        }
        return null; //cant identify the blending mode
    }
}