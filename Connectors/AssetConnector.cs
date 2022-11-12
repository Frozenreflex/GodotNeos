using FrooxEngine;

namespace GodotNeos.Connectors
{
    public abstract class AssetConnector : IAssetConnector
    {
        protected Asset Asset;
        public Engine Engine => Asset?.Engine;
        protected AssetManager AssetManager { get; private set; }

        public void Initialize(Asset asset)
        {
            Asset = asset;
            AssetManager = asset.AssetManager;
        }

        public abstract void Unload();
    }
}