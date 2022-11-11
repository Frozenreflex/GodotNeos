using System;
using CodeX;
using FrooxEngine;

namespace GodotNeos.Connectors
{
    public class SystemInfoConnector : ISystemInfo
    {
        private static bool IsLinux
        {
            get
            {
                var platform = (int) Environment.OSVersion.Platform;
                switch (platform)
                {
                    case 4:
                    case 6:
                        return true;
                    default:
                        return platform == 128;
                }
            }
        }
        public SystemInfoConnector(HeadOutputDevice headDevice)
        {
            Platform = !IsLinux ? Platform.Windows : Platform.Linux;
            OperatingSystem = Environment.OSVersion.ToString();
            HeadDevice = headDevice;
            UsingLinearSpace = true;
            IsGPUTexturePOTByteAligned = true;
        }

        public bool SupportsTextureFormat(TextureFormat format)
        {
            switch (format)
            {
                case TextureFormat.RGB24:
                case TextureFormat.RGBA32:
                case TextureFormat.RGBAHalf:
                case TextureFormat.RGBAFloat:
                case TextureFormat.BC1:
                case TextureFormat.BC2:
                case TextureFormat.BC3:
                    return true;
                default:
                    return false;
            }
        }

        public void RegisterThread(string name)
        {
        }

        public void BeginSample(string name)
        {
        }

        public void EndSample()
        {
        }

        public Platform Platform { get; set; }
        public HeadOutputDevice HeadDevice { get; set; }
        public string UniqueDeviceIdentifier { get; set; }
        public bool IsAOT => false;
        public string OperatingSystem { get; set; }
        public string CPU { get; set; }
        public string GPU { get; set; }
        public int? PhysicalCores { get; set;  }
        public long MemoryBytes { get; set;  }
        public long VRAMBytes { get; set;  }
        public int MaxTextureSize => 16384;
        public float TextureSizeRatio => 1f;
        public bool IsGPUTexturePOTByteAligned { get; set; }
        public bool UsingLinearSpace { get; set; }
        public float FPS { get; set; }
        public float ImmediateFPS { get; set; }
        public float RenderTime { get; set; }
        public float ExternalUpdateTime { get; set; }
    }
}