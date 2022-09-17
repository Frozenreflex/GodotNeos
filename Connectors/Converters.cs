using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BaseX;
using CodeX;
using Godot;

namespace GodotNeos.Connectors
{
    public static class Converters
    {
        public static Color ToGodot(this color v) => new(v.r, v.g, v.b, v.a);
        public static Quaternion ToGodot(this floatQ v) => new(v.x, v.y, v.z, v.w);
        public static Vector3 ToGodot(this float3 v) => new(v.x, v.y, v.z);
        public static Vector2 ToGodot(this float2 v) => new(v.x, v.y);
        public static float2 ToNeos(this Vector2 v) => new(v.x, v.y);

        private static readonly Dictionary<TextureFormat, Image.Format> _toGodotFormats =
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
        private static readonly Dictionary<Image.Format, TextureFormat> _toNeosFormats = _toGodotFormats.Values
            .ToDictionary(value => value, value => _toGodotFormats.First(x => x.Value.Equals(value)).Key);
        public static TextureFormat ToNeos(this Image.Format format)
        {
            _toNeosFormats.TryGetValue(format, out var a);
            return a == default ? TextureFormat.Unknown : a;
        }
        public static Image.Format ToGodot(this TextureFormat format)
        {
            _toGodotFormats.TryGetValue(format, out var a);
            return a == default ? Image.Format.Max : a;
        }
    }
}