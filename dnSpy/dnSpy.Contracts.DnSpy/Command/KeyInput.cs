/*
    Copyright (C) 2014-2019 de4dot@gmail.com

    This file is part of dnSpy

    dnSpy is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    dnSpy is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with dnSpy.  If not, see <http://www.gnu.org/licenses/>.
*/

using System;
using Avalonia.Input;

namespace dnSpy.Contracts.Command {
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
	public readonly struct KeyInput : IEquatable<KeyInput> {
		public static readonly KeyInput Default = new KeyInput(Key.None, KeyModifiers.None);

		public Key Key { get; }
		public KeyModifiers Modifiers { get; }

		public static KeyInput Create(Key key) => new KeyInput(key, KeyModifiers.None);
		public static KeyInput Control(Key key) => new KeyInput(key, KeyModifiers.Control);
		public static KeyInput Shift(Key key) => new KeyInput(key, KeyModifiers.Shift);
		public static KeyInput Alt(Key key) => new KeyInput(key, KeyModifiers.Alt);
		public static KeyInput ShiftAlt(Key key) => new KeyInput(key, KeyModifiers.Alt | KeyModifiers.Shift);
		public static KeyInput CtrlShift(Key key) => new KeyInput(key, KeyModifiers.Control | KeyModifiers.Shift);
		public static KeyInput CtrlAlt(Key key) => new KeyInput(key, KeyModifiers.Control | KeyModifiers.Alt);
		public static KeyInput CtrlShiftAlt(Key key) => new KeyInput(key, KeyModifiers.Control | KeyModifiers.Shift | KeyModifiers.Alt);

		public KeyInput(Key key, KeyModifiers modifiers) {
			Key = key;
			Modifiers = modifiers;
		}

		public KeyInput(KeyEventArgs e) {
			Key = e.Key;
			Modifiers = e.KeyModifiers;
		}

		public static bool operator ==(KeyInput a, KeyInput b) => a.Equals(b);
		public static bool operator !=(KeyInput a, KeyInput b) => !a.Equals(b);
		public bool Equals(KeyInput other) => Key == other.Key && Modifiers == other.Modifiers;
		public override bool Equals(object? obj) => obj is KeyInput && Equals((KeyInput)obj);
		public override int GetHashCode() => ((int)Key).GetHashCode() ^ ((int)Modifiers).GetHashCode();
		public override string ToString() => Modifiers == KeyModifiers.None ? GetKeyName() : $"{GetModifiers()}+{GetKeyName()}";

		string GetModifiers() {
			switch (Modifiers) {
			case KeyModifiers.None: return string.Empty;
			case KeyModifiers.Control: return "Ctrl";
			case KeyModifiers.Shift: return "Shift";
			case KeyModifiers.Alt: return "Alt";
			case KeyModifiers.Control | KeyModifiers.Shift: return "Ctrl+Shift";
			case KeyModifiers.Control | KeyModifiers.Alt: return "Ctrl+Alt";
			case KeyModifiers.Shift | KeyModifiers.Alt: return "Shift+Alt";
			case KeyModifiers.Control | KeyModifiers.Shift | KeyModifiers.Alt: return "Ctrl+Shift+Alt";
			default: return "???";
			}
		}

		string GetKeyName() {
			if (Key == Key.PageDown)
				return nameof(Key.PageDown);
			if (Key == Key.PageUp)
				return nameof(Key.PageUp);
			return Key.ToString();
		}
	}
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
}
