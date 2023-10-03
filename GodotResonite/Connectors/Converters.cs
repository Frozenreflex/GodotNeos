using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Elements.Assets;
using Elements.Core;
using Godot;

namespace GodotNeos.Connectors;

public static class Converters
{
    public static Color ToGodot(this color v) => new(v.r, v.g, v.b, v.a);

    public static Color ToGodot(this colorX v)
    {
        var v2 = v.LinearColor;
        return new Color(v2.r, v2.g, v2.b, v2.a);
    }
    //todo: keep note of negatives
    public static Quaternion ToGodot(this floatQ v) =>
        (Basis.FlipX.Inverse() * new Basis(new Quaternion(v.x, v.y, v.z, v.w)) * Basis.FlipX).GetRotationQuaternion();
    //???????????
    public static Color ToColor(this Vector4 v) => new(v.X, v.Y, v.Z, v.W);
    public static Vector4 ToGodot(this float4 v) => new(v.x, v.y, v.z, v.w);
    public static Vector3 ToGodot(this float3 v) => new(v.x, v.y, v.z);
    public static Vector3 ToGodotPosition(this float3 v) => new(-v.x, v.y, v.z);
    public static Vector2 ToGodot(this float2 v) => new(v.x, v.y);
    public static Vector2I ToGodot(this int2 i) => new(i.x, i.y);
    public static Projection ToGodot(this float4x4 m) =>
        new(m.Column0.ToGodot(), m.Column1.ToGodot(), m.Column2.ToGodot(), m.Column3.ToGodot());

    public static float2 ToNeos(this Vector2 v) => new(v.X, v.Y);

    private static readonly Dictionary<TextureFormat, Image.Format> ToGodotFormats =
        new()
        {
            {TextureFormat.RGB24, Image.Format.Rgb8},
            {TextureFormat.RGBA32, Image.Format.Rgba8},
            {TextureFormat.RGBAHalf, Image.Format.Rgba4444},
            {TextureFormat.RGBAFloat, Image.Format.Rgbaf},
            {TextureFormat.BC1, Image.Format.Dxt1},
            {TextureFormat.BC2, Image.Format.Dxt3},
            {TextureFormat.BC3, Image.Format.Dxt5}
        };

    private static readonly Dictionary<Image.Format, TextureFormat> ToNeosFormats = ToGodotFormats.Values
        .ToDictionary(value => value, value => ToGodotFormats.First(x => x.Value.Equals(value)).Key);

    public static TextureFormat ToNeos(this Image.Format format)
    {
        ToNeosFormats.TryGetValue(format, out var a);
        return a == default ? TextureFormat.Unknown : a;
    }

    public static Image.Format ToGodot(this TextureFormat format)
    {
        ToGodotFormats.TryGetValue(format, out var a);
        return a == default ? Image.Format.Max : a;
    }
}