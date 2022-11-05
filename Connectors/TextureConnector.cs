using CodeX;
using FrooxEngine;
using Godot;
using Cubemap = Godot.Cubemap;

namespace GodotNeos.Connectors
{
    public class TextureConnector : AssetConnector, ITexture2DConnector, ICubemapConnector
    {
        private TextureFilterMode _filterMode;
        private TextureWrapMode _wrapU;
        private TextureWrapMode _wrapV;
        public ImageTexture Texture { get; private set; }
        public Cubemap Cubemap { get; private set; }
        private Image _image;
        public override void Unload()
        {
            Texture?.Free();
            Cubemap?.Free();
        }
        public void SetTexture2DFormat(int width, int height, int mipmaps, TextureFormat format, AssetIntegrated onDone)
        {
            _image ??= new Image();
            _image.Convert(format.ToGodot());
        }
        public void SetTexture2DData(Bitmap2D data, int startMipLevel, TextureUploadHint hint, AssetIntegrated onSet)
        {
            _image ??= new Image();
            _image.CreateFromData(data.Size.x, data.Size.y, data.HasMipMaps, data.Format.ToGodot(), data.RawData);
        }
        public void SetTexture2DProperties(TextureFilterMode filterMode, int anisoLevel, TextureWrapMode wrapU, TextureWrapMode wrapV,
            float mipmapBias, AssetIntegrated onSet)
        {
            _wrapU = wrapU;
            _wrapV = wrapV;
        }
        public void SetCubemapFormat(int size, int mipmaps, TextureFormat format, AssetIntegrated onDone)
        {
        }
        public void SetCubemapData(BitmapCube data, int startMipLevel, AssetIntegrated onSet)
        {
            
        }
        public void SetCubemapProperties(TextureFilterMode filterMode, int anisoLevel, float mipmapBias, AssetIntegrated onSet)
        {
        }
    }
}