using System.IO;
using System.Linq;
using Elements.Core;
using Elements.Assets;
using FrooxEngine;
using Godot;
using Cubemap = Godot.Cubemap;

namespace GodotNeos.Connectors;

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
    private static Image.Format[] _compressedTypes = {Image.Format.Dxt1, Image.Format.Dxt3, Image.Format.Dxt5};

    public override void Unload()
    {
    }

    public void SetTexture2DFormat(int width, int height, int mipmaps, TextureFormat format, ColorProfile profile, AssetIntegrated onDone)
    {
        TextureCheck();
        var current = _image.GetFormat();
        var target = format.ToGodot();
        var size = _image.GetSize();
        if (size != Vector2I.Zero)
        {
            _image.Convert(target); 
            //TODO: we can't convert to and from compressed formats, we need to use compress and decompress
            if (size != new Vector2I(width, height)) _image.Resize(width, height);
            _texture.SetImage(_image);
        }
        onDone(true); //???
    }

    public void SetTexture2DData(Bitmap2D data, int startMipLevel, TextureUploadHint hint, AssetIntegrated onSet)
    {
        TextureCheck();
        var format = data.Format.ToGodot();
        _image.SetData(data.Size.x, data.Size.y, data.HasMipMaps, format, data.RawData);
        var compressed = _compressedTypes.Contains(format);
        /*
        if (_image.GetSize() != Vector2i.Zero)
        {
            if (compressed)
            {
                _image.Decompress();
                _image.FlipY();
                _image.Compress(Image.CompressMode.S3tc);
                //_image.Convert(format);
            }
            else
            {
                _image.FlipY();
            }
            //TODO: ???????????????????
        }
        */
        _texture.SetImage(_image);
        //_image.SavePng(Path.Combine(System.Environment.CurrentDirectory, "temp", _debug + "-" + format + ".png"));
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
    public void SetCubemapFormat(int size, int mipmaps, TextureFormat format, ColorProfile profile, AssetIntegrated onDone)
    {
        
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