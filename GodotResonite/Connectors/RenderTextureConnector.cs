using System;
using Elements.Core;
using FrooxEngine;
using Godot;

namespace GodotNeos.Connectors;

public class RenderTextureConnector : AssetConnector, IRenderTextureConnector, IGodotTexture
{
    public int2 Size { get; private set; }
    public bool HasAlpha { get; private set; }
    public Texture Texture { get; set; }

    public override void Unload()
    {
        Texture = null;
    }

    public void Update(int2 size, int depth, TextureFilterMode filterMode, int anisoLevel, TextureWrapMode wrapU,
        TextureWrapMode wrapV, Action onUpdated)
    {
        size = MathX.Clamp(in size, 4, 8192);
        Size = size;
    }
}