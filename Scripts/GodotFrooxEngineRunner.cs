using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using BaseX;
using FrooxEngine;
using Godot;
using GodotNeos.Connectors;
using GodotNeos.Drivers;
using Directory = System.IO.Directory;
using Engine = FrooxEngine.Engine;
using Environment = System.Environment;
using File = System.IO.File;
using Path = System.IO.Path;
using World = FrooxEngine.World;

namespace GodotNeos.Scripts
{
	public class GodotFrooxEngineRunner : Node
	{
		[Export]
		private Godot.Material Placeholder;
		private StreamWriter _logStream;
		public HeadOutputDevice OutputDevice = HeadOutputDevice.Autodetect;
		private SystemInfoConnector _infoConnector;
		private float _textureSizeRatio;
		private InternalResource _resources;
		private World _userspace;
		public static Spatial Root;
		public static Godot.Material PlaceholderMaterial;
		private bool _engineInitialized = false;
		private Stopwatch stopwatch = new Stopwatch();
		private List<World> _worlds = new List<World>();
		private Stopwatch _framerateStopwatch = new Stopwatch();
		private Stopwatch _externalStopwatch = new Stopwatch();
		private int _framerateCounter;
		public readonly List<IUpdater> Updaters = new List<IUpdater>();
		public static GodotFrooxEngineRunner Instance;

		private Engine _engine;
		//private System.Threading.Thread _godotThread;
		private string PrefixMessage(string str) => DateTime.Now.ToMillisecondTimeString() + " (??? FPS)\t" + str;

		public static void AddUpdater(IUpdater updater) => Instance.Updaters.Add(updater);
		public static void RemoveUpdater(IUpdater updater) => Instance.Updaters.Remove(updater);

		public override void _Ready()
		{
			Instance = this;
			/*
			var types = typeof(Unsafe).GetMethods();
			foreach (var t in types)
			{
				GD.Print(t.Name);
			}
			*/
			Root = GetParent() as Spatial;
			PlaceholderMaterial = Placeholder;
			/*
			var lib = Environment.GetEnvironmentVariable("LD_LIBRARY_PATH");
			if (!string.IsNullOrWhiteSpace(lib)) lib += ",";
			lib += Path.Combine(Environment.CurrentDirectory, "lib");
			GD.Print(lib);
			Environment.SetEnvironmentVariable("LD_LIBRARY_PATH", lib);
			*/
			var appPath = Path.GetDirectoryName(Environment.CurrentDirectory);
			GD.Print("-------------------------------------------------------------");
			GD.Print("Starting FrooxEngineRunner");
			//GD.Print("Graphics Memory Size: " + ;
			var type = Type.GetType("Mono.Runtime");
			if (type != null)
			{
				var method = type.GetMethod("GetDisplayName", BindingFlags.Static | BindingFlags.NonPublic);
				if (method != null) GD.Print("MonoRuntime: " + method.Invoke(null, null));
			}
			/*
		var current = System.Threading.Thread.CurrentThread;
		if (string.IsNullOrEmpty(current.Name))
			current.Name = "GodotThread";
		current.Priority = System.Threading.ThreadPriority.Highest;
		_godotThread = current;
		*/
			var args = Environment.GetCommandLineArgs();
			var useStereoDisplay = false;
			string text = null;
			string text2 = null;
			for (var j = 0; j < args.Length; j++)
			{
				var text3 = args[j].Replace("-", "").ToLower();
				var flag = j + 1 < args.Length;
				foreach (HeadOutputDevice value in Enum.GetValues(typeof(HeadOutputDevice)))
				{
					if (text3 == value.ToString().ToLower())
					{
						OutputDevice = value;
					}
				}
				if (text3 == "TextureSizeRatio".ToLower() && flag && int.TryParse(args[j + 1], out var result))
				{
					_textureSizeRatio = result / 100f;
				}
				if (text3 == "DataPath".ToLower() && flag)
				{
					text = args[j + 1];
					j++;
				}
				if (text3 == "CachePath".ToLower() && flag)
				{
					text2 = args[j + 1];
					j++;
				}
				if (text3 == "StereoDisplay".ToLower())
				{
					useStereoDisplay = true;
				}
			}
			var dataPath = text ?? Path.Combine(Environment.CurrentDirectory, "Data");
			var cachePath = text2 ?? Path.Combine(Environment.CurrentDirectory, "Cache");
			Directory.CreateDirectory("Logs");
			var path = UniLog.GenerateLogName(Engine.VersionNumber);
			_logStream = File.CreateText(Path.Combine("Logs", path));
			UniLog.OnLog += delegate(string str)
			{
				str = PrefixMessage(str);
				if (str.Contains("Exception")) str = str + "\n\n" + Environment.StackTrace;
				//GD.Print(str);
				lock (_logStream)
				{
					_logStream.WriteLine(str);
					_logStream.Flush();
				}
			};
			UniLog.OnError += delegate(string str)
			{
				str = PrefixMessage(str);
				if (str.Contains("Exception")) str = str + "\n\n" + Environment.StackTrace;
				//GD.Print(str);
				lock (_logStream)
				{
					_logStream.WriteLine(str);
					_logStream.Flush();
				}
			};
			AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
			SteamConnector.InitializeSteamAPI();
			if (SteamConnector.IsRemotePlayActive())
			{
				UniLog.Log("Steam Remote Play is active, defaulting to Screen mode");
				OutputDevice = HeadOutputDevice.Screen;
			}
			
			//todo: openxr and autodetecting the device
			OutputDevice = HeadOutputDevice.Screen;
			
			_infoConnector = new SystemInfoConnector(OutputDevice);
			_engine = new Engine();
			_resources = new InternalResource();
			try
			{
				var result = _engine.Initialize(appPath, dataPath, cachePath, _infoConnector, _resources, false);
			}
			catch (Exception e)
			{
				_engine = null;
				GD.Print("Exception initializing engine!\n" + e + "\n" + e.StackTrace);
			}
			var keyboardDriver = new KeyboardDriver();
			keyboardDriver.Name = "KeyboardDriver";
			Root.CallDeferred("add_child", keyboardDriver);
			_engine.InputInterface.RegisterKeyboardDriver(keyboardDriver);
			//root.AddChild(keyboardDriver);
			var mouseDriver = new MouseDriver();
			mouseDriver.Name = "MouseDriver";
			Root.CallDeferred("add_child", mouseDriver);
			_engine.InputInterface.RegisterMouseDriver(mouseDriver);
			//root.AddChild(mouseDriver);

			_userspace = Userspace.SetupUserspace(_engine);
			_engineInitialized = true;
			UniLog.Log("Engine initialized");
		}
		private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e) =>
			GD.PrintErr("Unhandled Exception!\n" + e?.ExceptionObject);

		public override void _Process(float delta)
		{
			if (!_engineInitialized) return;
			stopwatch.Restart();
			_externalStopwatch.Stop();
			try
			{
				if (_engine == null) return;
				_infoConnector.ExternalUpdateTime = _externalStopwatch.ElapsedMilliseconds * 0.001f;
				if (!_framerateStopwatch.IsRunning)
				{
					_framerateStopwatch.Restart();
				}
				else
				{
					_framerateCounter++;
					var elapsedMilliseconds = _framerateStopwatch.ElapsedMilliseconds;
					if (elapsedMilliseconds >= 500)
					{
						if (_infoConnector != null)
						{
							_infoConnector.FPS = _framerateCounter / (elapsedMilliseconds * 0.001f);
						}
						_framerateCounter = 0;
						_framerateStopwatch.Restart();
					}
				}
				/*
				if (XRStats.TryGetGPUTimeLastFrame(out var gpuTimeLastFrame))
				{
					systemInfoConnector.RenderTime = gpuTimeLastFrame * 0.001f;
				}
			
				else
				{
					_infoConnector.RenderTime = -1f;
				}
				*/
				_infoConnector.RenderTime = -1f;
				if (_infoConnector != null)
				{
					_infoConnector.ImmediateFPS = 1f / delta;
				}
				var screen = OS.GetScreenSize();
				_engine.InputInterface.UpdateWindowResolution(new int2((int)screen.x, (int)screen.y));
				_engine.RunUpdateLoop(6);
				var focusedWorld = _engine.WorldManager.FocusedWorld;
				if (focusedWorld != null)
				{
					var vR_Active = _engine.InputInterface.VR_Active;
					_engine.WorldManager.GetWorlds(_worlds);
					foreach (var world in _worlds)
					{
						/*
						if (world.Focus != World.WorldFocus.Overlay && world.Focus != World.WorldFocus.PrivateOverlay)
							continue;
							*/
						var obj = ((WorldConnector)world.Connector).SlotRoot;
						obj.Translation = -world.LocalUserGlobalPosition.ToGodot();
						obj.Rotation = world.LocalUserGlobalRotation.ToGodot().GetEuler();
						obj.Scale = world.LocalUserGlobalScale.ToGodot();
					}
					_worlds.Clear();
				}
				/*
				if (focusedWorld != _lastFocusedWorld)
				{
					UpdateDynamicGI(immediate: true);
					_lastFocusedWorld = focusedWorld;
					StartCoroutine(UpdateDynamicGIDelayed());
				}
				if (engine.InputInterface.VR_Active != _lastVRactive)
				{
					_lastVRactive = engine.InputInterface.VR_Active;
					if (_lastVRactive.Value)
					{
						QualitySettings.lodBias = 3.8f;
						QualitySettings.vSyncCount = 0;
						QualitySettings.maxQueuedFrames = 0;
					}
					else
					{
						QualitySettings.lodBias = 2f;
						QualitySettings.vSyncCount = 1;
						QualitySettings.maxQueuedFrames = 2;
					}
				}
				*/
				foreach (var updater in Updaters) updater.TickUpdate(delta);
			}
			catch (Exception ex2)
			{
				UniLog.Error(ex2.ToString());
				//_engine = null;
			}
		}
	}
}
