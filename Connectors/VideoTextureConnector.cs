//TODO: we should be using a gdextension instead of piping this through c#
/*
using System;
using System.Runtime.InteropServices;
using BaseX;
using CodeX;
using FrooxEngine;
using Godot;
using GodotNeos.Scripts;
using LibVLCSharp.Shared;

namespace GodotNeos.Connectors;

public class VideoTextureConnector : AssetConnector, IVideoTextureConnector, IGodotTexture, IUpdater
{
    private static LibVLC _vlc;
    private MediaPlayer _player;
    private World _world;
    private PlaybackCallback _callback;

    public int2 Size { get; private set; }

    private int2 _size
    {
        get
        {
            uint x = 0;
            uint y = 0;
            _player.Size(0, ref x, ref y);
            return new int2((int)x, (int)y);
        }
    }
    public bool HasAlpha { get; private set; }
    public float Length => _player?.Length ?? 0;
    public float CurrentClockError { get; private set; }
    public string PlaybackEngine => "LibVLC";
    public Texture Texture => _imageTex;
    private ImageTexture _imageTex;
    private Image _image;
    private bool _background;
    private int? _defaultTrack;
    private int? _lastTrack;
    private int? _trackIndex;
    private float _volume;
    private float _playCooloff;
    private float _pauseCooloff;
    private byte[] _bytes;

    public override void Unload()
    {
        _player?.Media?.Dispose();
        _player?.Dispose();
        GodotFrooxEngineRunner.RemoveUpdater(this);
    }

    public void LoadLocal(string path, string forceEngine, string mime, AssetIntegrated onReady, Action onTextureUpdated)
    {
        LoadFromSource(path, onReady);
    }

    public void LoadStream(string uri, string forceEngine, string mime, AssetIntegrated onReady, Action onTextureUpdated)
    {
        LoadFromSource(uri, onReady);
    }

    private void LoadFromSource(string uri, AssetIntegrated onLoaded)
    {
        _vlc ??= new LibVLC();
        _player ??= new MediaPlayer(_vlc);
        _player.Media?.Dispose();
        _player.Media = new Media(_vlc, uri);
        var s = _size;
        Size = _size;
        _player.SetVideoFormat("RV32", (uint)s.x, (uint)s.y, Align(s.x * 4));
        _player.SetVideoCallbacks(Lock, null, null);
        onLoaded(true);
    }
    private IntPtr Lock(IntPtr opaque, IntPtr planes)
    {
        var size = Size;
        _bytes = new byte[size.x * size.y * 4];
        Marshal.Copy(planes, _bytes, 0, _bytes.Length);
        return IntPtr.Zero;
    }
    private static uint Align(int size) => Align((uint) size);

    private static uint Align(uint size)
    {
        if (size % 32 == 0) return size;
        return (size / 32 + 1) * 32;
    }

    public void SetTextureProperties(TextureFilterMode filterMode, int anisoLevel, TextureWrapMode wrapU, TextureWrapMode wrapV)
    {
        
    }

    public void SetPlaybackProperties(int? audioTrackIndex)
    {
        _trackIndex = audioTrackIndex;
    }

    public void Setup(World world, PlaybackCallback callback)
    {
        _world = world;
        _callback = callback;
        _imageTex = new ImageTexture();
        _image = new Image();
        GodotFrooxEngineRunner.AddUpdater(this);
    }

    public void AudioRead<S>(Span<S> buffer) where S : unmanaged, IAudioSample<S>
    {
        
    }
    private PlaybackState GetPlayback() => _callback?.Invoke() ?? new PlaybackState(false, false, 0.0, 0.0f);
    
    public void TickUpdate(float delta)
    {
        var invalidLength = float.IsPositiveInfinity(Length);
        if (_world.Focus == World.WorldFocus.Background)
        {
            if (!_player.IsPlaying || _background)
                return;
            _player.Mute = true;
            if (!invalidLength) _player.Pause();
            _background = true;
        }
        else
        {
            _defaultTrack ??= _player.AudioTrack;
            if (_lastTrack != _trackIndex)
            {
                if (!_trackIndex.HasValue) _player.SetAudioTrack(_defaultTrack.Value);
                else
                {
                    var tracks = _player.AudioTrackDescription;
                    if (tracks.Length != 0)
                    {
                        var index = MathX.Clamp(_trackIndex.Value, 0, tracks.Length);
                        _player.SetAudioTrack(tracks[index].Id);
                    }
                }
                _lastTrack = _trackIndex;
            }
            _background = false;
            var state = GetPlayback();
            _volume = MathX.Clamp01(state.volume);
            _player.Volume = state.play ? 100 : 0;
            if (invalidLength)
            {
                if (state.play && _player.IsPlaying && _playCooloff <= 0)
                {
                    _player.Play();
                    _player.Position = 0;
                    _playCooloff = 2;
                    _pauseCooloff = 0;
                }
                _playCooloff -= delta;
                _pauseCooloff -= delta;
            }
            else
            {
                if (state.play)
                {
                    _pauseCooloff = 0;
                    if (!_player.IsPlaying && _playCooloff <= 0)
                    {
                        _player.Time = (long)(state.position * 1000);
                        _player.Play();
                        _playCooloff = 2;
                    }
                    _playCooloff -= delta;
                    _image.SetData(Size.x, Size.Y, false, Image.Format.Rgba8, _bytes);
                }
                else
                {
                    _playCooloff = 0;
                    if (_player.IsPlaying && _pauseCooloff <= 0)
                    {
                        _pauseCooloff = 2;
                        _player.Pause();
                    }
                    _pauseCooloff -= delta;
                }
                CurrentClockError = (float)(_player.Time * 0.001 - state.position);
            }
        }
    }
}
*/