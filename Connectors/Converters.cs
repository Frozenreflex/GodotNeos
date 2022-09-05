using System;
using System.Runtime.CompilerServices;
using BaseX;
using CodeX;
using Godot;

namespace GodotNeos.Connectors
{
    public static class Converters
    {
        public static Color ToGodot(this color v) => new Color(v.r, v.g, v.b, v.a);
        public static Quat ToGodot(this floatQ v) => new Quat(v.x, v.y, v.z, v.w);
        public static Vector3 ToGodot(this float3 v) => new Vector3(v.x, v.y, v.z);
        public static Vector2 ToGodot(this float2 v) => new Vector2(v.x, v.y);
        public static float2 ToNeos(this Vector2 v) => new float2(v.x, v.y);
        public static TextureFormat ToNeos(Image.Format format)
        {
            switch (format)
            {
                case Image.Format.Rgb8:
                    return TextureFormat.RGB24;
                case Image.Format.Rgba8:
                    return TextureFormat.RGBA32;
                case Image.Format.Rgba4444:
                    return TextureFormat.RGBAHalf;
                case Image.Format.Rgbaf:
                    return TextureFormat.RGBAFloat;
                default:
                    throw new ArgumentOutOfRangeException(nameof(format), format, null);
            }
        }
        public static Image.Format ToGodot(TextureFormat format)
        {
            switch (format)
            {
                case TextureFormat.RGB24:
                    return Image.Format.Rgb8;
                case TextureFormat.RGBA32:
                    return Image.Format.Rgba8;
                case TextureFormat.RGBAHalf:
                    return Image.Format.Rgba4444;
                case TextureFormat.RGBAFloat:
                    return Image.Format.Rgbaf;
                default:
                    return Image.Format.Max;
            }
        }
    }
}