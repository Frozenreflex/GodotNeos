using System.IO;
using CodeX;
using FrooxEngine;
using Godot;
using Cubemap = Godot.Cubemap;

namespace GodotNeos.Connectors
{
    public class TextureConnector : AssetConnector, ITexture2DConnector, ICubemapConnector, IGodotTexture
    {
        private TextureFilterMode _filterMode;
        private TextureWrapMode _wrapU;
        private TextureWrapMode _wrapV;
        public Texture Texture => _texture;
        public Cubemap Cubemap { get; private set; }
        private Image _image;
        private ImageTexture _texture;
        private static int _debug;

        // ReSharper disable BitwiseOperatorOnEnumWithoutFlags
        private static int _compressedTypes = (int) (Image.Format.Dxt1 | Image.Format.Dxt3 | Image.Format.Dxt5);

        public override void Unload()
        {
        }

        public void SetTexture2DFormat(int width, int height, int mipmaps, TextureFormat format, AssetIntegrated onDone)
        {
            TextureCheck();
            var current = _image.GetFormat();
            var target = format.ToGodot();
            var size = _image.GetSize();
            if (size != Vector2i.Zero)
            {
                _image.Convert(
                    target); //TODO: we can't convert to and from compressed formats, we need to use compress and decompress
                if (size != new Vector2i(width, height)) _image.Resize(width, height);
                _texture.SetImage(_image);
            }

            onDone(true); //???
        }

        public void SetTexture2DData(Bitmap2D data, int startMipLevel, TextureUploadHint hint, AssetIntegrated onSet)
        {
            TextureCheck();
            var format = data.Format.ToGodot();
            _image = Image.CreateFromData(data.Size.x, data.Size.y, data.HasMipMaps, format, data.RawData);
            if (_image.GetSize() != Vector2i.Zero && format == Image.Format.Dxt5)
            {
                //TODO: replace this with a better Y flipping algorithm
                var flip = new Image();
                flip.CopyFrom(_image);
                flip.Decompress();
                flip.FlipY();
                flip.Compress(Image.CompressMode.S3tc);
                flip.Convert(format);
                _image.CopyFrom(flip);
            }

            _texture.SetImage(_image);
            //_image.SavePng(Path.Combine(System.Environment.CurrentDirectory, "temp", _debug + ".png"));
            //GD.Print($"{_debug}: {data.Format.ToGodot().ToString()}");
            _debug++;
            onSet(false); //???
        }

        public void SetTexture2DProperties(TextureFilterMode filterMode, int anisoLevel, TextureWrapMode wrapU,
            TextureWrapMode wrapV,
            float mipmapBias, AssetIntegrated onSet)
        {
            _wrapU = wrapU;
            _wrapV = wrapV;
        }

        public void SetCubemapFormat(int size, int mipmaps, TextureFormat format, AssetIntegrated onDone)
        {
            //todo
        }

        public void SetCubemapData(BitmapCube data, int startMipLevel, AssetIntegrated onSet)
        {
        }

        public void SetCubemapProperties(TextureFilterMode filterMode, int anisoLevel, float mipmapBias,
            AssetIntegrated onSet)
        {
        }

        private void TextureCheck()
        {
            _image ??= new Image();
            _texture ??= new ImageTexture();
        }
    }
}