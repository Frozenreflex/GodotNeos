using BaseX;
using FrooxEngine;
using Godot;
using GodotNeos.Connectors;

namespace GodotNeos.Drivers
{
	public class MouseDriver : Node, IMouseDriver
	{
		public static bool BlockMouseButtons;
		private bool? _lastMouseLocked;
		private int2? _lastLockPosition;
		private float _delta;
		private int _scrollDelta;
		private float2 _mouseDelta;
		public override void _Process(float delta)
		{
			_delta = delta;
		}
		public override void _Input(InputEvent @event)
		{
			if (@event is InputEventMouseMotion emm)
			{
				_mouseDelta += emm.Speed.ToNeos() / 1080;
			}
			if (@event is InputEventMouseButton emb)
			{
				if (!emb.IsPressed()) return;
				switch (emb.ButtonIndex)
				{
					case (int) ButtonList.WheelUp:
						_scrollDelta++;
						break;
					case (int) ButtonList.WheelDown:
						_scrollDelta--;
						break;
				}
			}
			//unity does 'delta wheel', while godot treats mouse wheel as buttons
		}
		public void UpdateMouse(Mouse mouse)
		{
			var input = mouse.Input;
			var mouseButtons = Input.GetMouseButtonMask();
			mouse.IsDeviceActive = true;
			mouse.LeftButton.UpdateState((mouseButtons & (int)ButtonList.MaskLeft) == 1);
			mouse.RightButton.UpdateState((mouseButtons & (int)ButtonList.MaskRight) == 1);
			mouse.MiddleButton.UpdateState((mouseButtons & (int)ButtonList.MaskMiddle) == 1);
			mouse.MouseButton4.UpdateState((mouseButtons & (int)ButtonList.MaskXbutton1) == 1);
			mouse.MouseButton5.UpdateState((mouseButtons & (int)ButtonList.MaskXbutton2) == 1);
			mouse.DirectDelta.UpdateValue(_mouseDelta, _delta);
			_mouseDelta = float2.Zero;
			var scroll = _scrollDelta;
			_scrollDelta = 0;
			var scrollDelta = new float2(0, scroll * 100);
			mouse.ScrollWheelDelta.UpdateValue(scrollDelta, _delta);
			mouse.NormalizedScrollWheelDelta.UpdateValue(scrollDelta / mouse.Input.PrimaryResolution.y, _delta);
			var @int = input.CursorLockPosition ?? _lastLockPosition;
			mouse.Position.UpdateValue(@int ?? GetViewport().GetMousePosition().ToNeos(), _delta);
			if (input.CursorLockPosition.HasValue)
				Input.WarpMousePosition(((float2) input.CursorLockPosition.Value).ToGodot());
			if (input.IsCursorLocked == _lastMouseLocked)
			{
				var cursorLockPosition = input.CursorLockPosition;
				var lastLockPosition = _lastLockPosition;
				bool flag;
				if (cursorLockPosition.HasValue != lastLockPosition.HasValue)
					flag = true;
				else if (!cursorLockPosition.HasValue)
					flag = false;
				else
				{
					var v2 = cursorLockPosition.GetValueOrDefault();
					var b = lastLockPosition.GetValueOrDefault();
					flag = v2 != b;
				}
				if (!flag) return;
			}
			var lastLockPosition2 = _lastLockPosition;
			_lastMouseLocked = input.IsCursorLocked;
			_lastLockPosition = input.CursorLockPosition;
			if (input.IsCursorLocked)
			{
				Input.MouseMode = _lastLockPosition.HasValue
					? Input.MouseModeEnum.Captured
					: Input.MouseModeEnum.Hidden;
				GD.Print(Input.MouseMode.ToString());
				return;
			}
			Input.MouseMode = Input.MouseModeEnum.Visible;
			GD.Print(Input.MouseMode.ToString());
			if (lastLockPosition2.HasValue) Input.WarpMousePosition(((float2) lastLockPosition2.Value).ToGodot());
		}
	}
}
