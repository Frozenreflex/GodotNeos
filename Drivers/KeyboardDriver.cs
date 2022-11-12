using FrooxEngine;
using Godot;
using Key = FrooxEngine.Key;

namespace GodotNeos.Drivers
{
    public partial class KeyboardDriver : Node, IKeyboardDriver
    {
        private string _typeDelta = "";

        public override void _Input(InputEvent @event)
        {
            if (@event is not InputEventKey {Pressed: true} keyEvent) return;
            var scancode = keyEvent.Keycode;
            if (OS.IsKeycodeUnicode((long) scancode)) _typeDelta += OS.GetKeycodeString(scancode);
        }

        public bool GetKeyState(Key key)
        {
            var key2 = ToGodot(key);
            return key2 != Godot.Key.Unknown && Input.IsKeyPressed(key2);
        }

        public string GetTypeDelta()
        {
            var result = _typeDelta;
            _typeDelta = "";
            return result;
        }

        private static Godot.Key ToGodot(Key key)
        {
            return key switch
            {
                Key.None => Godot.Key.Unknown,
                Key.Backspace => Godot.Key.Backspace,
                Key.Tab => Godot.Key.Tab,
                Key.Clear => Godot.Key.Clear,
                Key.Return => Godot.Key.Enter,
                Key.Pause => Godot.Key.Pause,
                Key.Escape => Godot.Key.Escape,
                Key.Space => Godot.Key.Space,
                Key.Exclaim => Godot.Key.Exclam,
                Key.DoubleQuote => Godot.Key.Quotedbl,
                Key.Hash => Godot.Key.Numbersign,
                Key.Dollar => Godot.Key.Dollar,
                Key.Ampersand => Godot.Key.Ampersand,
                Key.Quote => Godot.Key.Apostrophe,
                Key.LeftParenthesis => Godot.Key.Parenleft,
                Key.RightParenthesis => Godot.Key.Parenright,
                Key.Asterisk => Godot.Key.Asterisk,
                Key.Plus => Godot.Key.Plus,
                Key.Comma => Godot.Key.Comma,
                Key.Minus => Godot.Key.Minus,
                Key.Period => Godot.Key.Period,
                Key.Slash => Godot.Key.Slash,
                Key.Alpha0 => Godot.Key.Key0,
                Key.Alpha1 => Godot.Key.Key1,
                Key.Alpha2 => Godot.Key.Key2,
                Key.Alpha3 => Godot.Key.Key3,
                Key.Alpha4 => Godot.Key.Key4,
                Key.Alpha5 => Godot.Key.Key5,
                Key.Alpha6 => Godot.Key.Key6,
                Key.Alpha7 => Godot.Key.Key7,
                Key.Alpha8 => Godot.Key.Key8,
                Key.Alpha9 => Godot.Key.Key9,
                Key.Colon => Godot.Key.Colon,
                Key.Semicolon => Godot.Key.Semicolon,
                Key.Less => Godot.Key.Less,
                Key.Equals => Godot.Key.Equal,
                Key.Greater => Godot.Key.Greater,
                Key.Question => Godot.Key.Question,
                Key.At => Godot.Key.At,
                Key.VerticalBar => Godot.Key.Bar,
                Key.LeftBracket => Godot.Key.Bracketleft,
                Key.Backslash => Godot.Key.Backslash,
                Key.RightBracket => Godot.Key.Bracketright,
                Key.Caret => Godot.Key.Asciicircum,
                Key.Underscore => Godot.Key.Underscore,
                Key.BackQuote => Godot.Key.Quoteleft,
                Key.A => Godot.Key.A,
                Key.B => Godot.Key.B,
                Key.C => Godot.Key.C,
                Key.D => Godot.Key.D,
                Key.E => Godot.Key.E,
                Key.F => Godot.Key.F,
                Key.G => Godot.Key.G,
                Key.H => Godot.Key.H,
                Key.I => Godot.Key.I,
                Key.J => Godot.Key.J,
                Key.K => Godot.Key.K,
                Key.L => Godot.Key.L,
                Key.M => Godot.Key.M,
                Key.N => Godot.Key.N,
                Key.O => Godot.Key.O,
                Key.P => Godot.Key.P,
                Key.Q => Godot.Key.Q,
                Key.R => Godot.Key.R,
                Key.S => Godot.Key.S,
                Key.T => Godot.Key.T,
                Key.U => Godot.Key.U,
                Key.V => Godot.Key.V,
                Key.W => Godot.Key.W,
                Key.X => Godot.Key.X,
                Key.Y => Godot.Key.Y,
                Key.Z => Godot.Key.Z,
                Key.Percent => Godot.Key.Percent,
                Key.Tilde => Godot.Key.Asciitilde,
                Key.LeftBrace => Godot.Key.Braceleft,
                Key.RightBrace => Godot.Key.Braceright,
                Key.Delete => Godot.Key.Delete,
                Key.Keypad0 => Godot.Key.Kp0,
                Key.Keypad1 => Godot.Key.Kp1,
                Key.Keypad2 => Godot.Key.Kp2,
                Key.Keypad3 => Godot.Key.Kp3,
                Key.Keypad4 => Godot.Key.Kp4,
                Key.Keypad5 => Godot.Key.Kp5,
                Key.Keypad6 => Godot.Key.Kp6,
                Key.Keypad7 => Godot.Key.Kp7,
                Key.Keypad8 => Godot.Key.Kp8,
                Key.Keypad9 => Godot.Key.Kp9,
                Key.KeypadPeriod => Godot.Key.KpPeriod,
                Key.KeypadDivide => Godot.Key.KpDivide,
                Key.KeypadMultiply => Godot.Key.KpMultiply,
                Key.KeypadMinus => Godot.Key.KpSubtract,
                Key.KeypadPlus => Godot.Key.KpAdd,
                Key.KeypadEnter => Godot.Key.KpEnter,
                Key.KeypadEquals => Godot.Key.Equal,
                Key.UpArrow => Godot.Key.Up,
                Key.DownArrow => Godot.Key.Down,
                Key.RightArrow => Godot.Key.Right,
                Key.LeftArrow => Godot.Key.Left,
                Key.Insert => Godot.Key.Insert,
                Key.Home => Godot.Key.Home,
                Key.End => Godot.Key.End,
                Key.PageUp => Godot.Key.Pageup,
                Key.PageDown => Godot.Key.Down,
                Key.F1 => Godot.Key.F1,
                Key.F2 => Godot.Key.F2,
                Key.F3 => Godot.Key.F3,
                Key.F4 => Godot.Key.F4,
                Key.F5 => Godot.Key.F5,
                Key.F6 => Godot.Key.F6,
                Key.F7 => Godot.Key.F7,
                Key.F8 => Godot.Key.F8,
                Key.F9 => Godot.Key.F9,
                Key.F10 => Godot.Key.F10,
                Key.F11 => Godot.Key.F11,
                Key.F12 => Godot.Key.F12,
                Key.F13 => Godot.Key.F13,
                Key.F14 => Godot.Key.F14,
                Key.F15 => Godot.Key.F15,
                Key.Numlock => Godot.Key.Numlock,
                Key.CapsLock => Godot.Key.Capslock,
                Key.ScrollLock => Godot.Key.Scrolllock,
                Key.RightShift => Godot.Key.Unknown,
                Key.LeftShift => Godot.Key.Unknown,
                Key.RightControl => Godot.Key.Unknown,
                Key.LeftControl => Godot.Key.Unknown,
                Key.RightAlt => Godot.Key.Unknown,
                Key.LeftAlt => Godot.Key.Unknown,
                Key.RightApple => Godot.Key.SuperR,
                Key.LeftApple => Godot.Key.SuperL,
                Key.LeftWindows => Godot.Key.SuperL,
                Key.RightWindows => Godot.Key.SuperR,
                Key.AltGr => Godot.Key.Asciitilde,
                Key.Help => Godot.Key.Help,
                Key.Print => Godot.Key.Print,
                Key.SysReq => Godot.Key.Sysreq,
                Key.Break => Godot.Key.Unknown,
                Key.Menu => Godot.Key.Menu,
                Key.Shift => Godot.Key.Shift,
                Key.Control => Godot.Key.Ctrl,
                Key.Alt => Godot.Key.Alt,
                Key.Windows => Godot.Key.Unknown,
                _ => Godot.Key.Unknown
            };
        }
    }
}