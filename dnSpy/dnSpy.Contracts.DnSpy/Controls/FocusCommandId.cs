/*
    Copyright (C) 2026 Variant9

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
using System.Collections.Generic;
using Avalonia.Input;
using Avalonia.Input.Platform;

namespace dnSpy.Contracts.Controls {
	/// <summary>
	/// A command that acts on the focused element, eg. copy. It's executed by walking from the focused element (or a
	/// given element) up the visual tree to the first control with a handler for it that can execute
	/// (<see cref="ControlCommands.Execute(FocusCommandId, Avalonia.Visual)"/>). Handlers are added with
	/// <see cref="IWpfCommands.Add(FocusCommandId, System.Windows.Input.ICommand)"/> and
	/// <see cref="ControlCommands.AddFocusHandler(Avalonia.Controls.Control, FocusCommandId, System.Windows.Input.ICommand)"/>.
	/// A control with a handler also executes it when one of the command's key gestures
	/// (<see cref="FocusCommandIdExtensions.GetKeyGestures(FocusCommandId, PlatformHotkeyConfiguration)"/>) is pressed in it.
	/// The key gestures below are the ones used on Windows and Linux; on macOS, Cmd replaces Ctrl in the Ctrl+letter ones.
	/// </summary>
	public enum FocusCommandId {
		/// <summary>
		/// Copy (Ctrl+C, Ctrl+Insert)
		/// </summary>
		Copy,

		/// <summary>
		/// Cut (Ctrl+X, Shift+Delete)
		/// </summary>
		Cut,

		/// <summary>
		/// Paste (Ctrl+V, Shift+Insert)
		/// </summary>
		Paste,

		/// <summary>
		/// Select all (Ctrl+A)
		/// </summary>
		SelectAll,

		/// <summary>
		/// Delete (Delete)
		/// </summary>
		Delete,

		/// <summary>
		/// Find (Ctrl+F)
		/// </summary>
		Find,

		/// <summary>
		/// Replace (Ctrl+H)
		/// </summary>
		Replace,

		/// <summary>
		/// Open (Ctrl+O)
		/// </summary>
		Open,

		/// <summary>
		/// Save (Ctrl+S)
		/// </summary>
		Save,

		/// <summary>
		/// Close (no key gesture)
		/// </summary>
		Close,

		/// <summary>
		/// Navigate back (Alt+Left, Backspace, Browser Back)
		/// </summary>
		BrowseBack,

		/// <summary>
		/// Navigate forward (Alt+Right, Shift+Backspace, Browser Forward)
		/// </summary>
		BrowseForward,
	}

	/// <summary>
	/// <see cref="FocusCommandId"/> extension methods
	/// </summary>
	public static class FocusCommandIdExtensions {
		/// <summary>
		/// Gets the key gestures that execute <paramref name="command"/>. Copy, cut, paste, select all and navigate back
		/// use the platform's gestures, plus Shift+Delete for cut and Backspace and Browser Back for navigate back if the
		/// platform doesn't list them. Find, replace, open and save use the platform's command key (Ctrl, or Cmd on macOS).
		/// </summary>
		/// <param name="command">Command</param>
		/// <param name="hotkeys">The platform's hotkeys, eg. <see cref="Avalonia.Application.PlatformSettings"/>'s
		/// <see cref="Avalonia.Platform.IPlatformSettings.HotkeyConfiguration"/></param>
		/// <returns>The key gestures, in the order they're matched</returns>
		public static IReadOnlyList<KeyGesture> GetKeyGestures(this FocusCommandId command, PlatformHotkeyConfiguration hotkeys) {
			if (hotkeys is null)
				throw new ArgumentNullException(nameof(hotkeys));
			var cmdMods = hotkeys.CommandModifiers;
			switch (command) {
			case FocusCommandId.Copy: return Combine(hotkeys.Copy);
			case FocusCommandId.Cut: return Combine(hotkeys.Cut, new KeyGesture(Key.Delete, KeyModifiers.Shift));
			case FocusCommandId.Paste: return Combine(hotkeys.Paste);
			case FocusCommandId.SelectAll: return Combine(hotkeys.SelectAll);
			case FocusCommandId.Delete: return new[] { new KeyGesture(Key.Delete) };
			case FocusCommandId.Find: return new[] { new KeyGesture(Key.F, cmdMods) };
			case FocusCommandId.Replace: return new[] { new KeyGesture(Key.H, cmdMods) };
			case FocusCommandId.Open: return new[] { new KeyGesture(Key.O, cmdMods) };
			case FocusCommandId.Save: return new[] { new KeyGesture(Key.S, cmdMods) };
			case FocusCommandId.Close: return Array.Empty<KeyGesture>();
			case FocusCommandId.BrowseBack: return Combine(hotkeys.Back, new KeyGesture(Key.Back), new KeyGesture(Key.BrowserBack));
			case FocusCommandId.BrowseForward: return new[] { new KeyGesture(Key.Right, KeyModifiers.Alt), new KeyGesture(Key.Back, KeyModifiers.Shift), new KeyGesture(Key.BrowserForward) };
			default: throw new ArgumentOutOfRangeException(nameof(command));
			}
		}

		static KeyGesture[] Combine(List<KeyGesture> platformGestures, params KeyGesture[] extraGestures) {
			var list = new List<KeyGesture>(platformGestures);
			foreach (var gesture in extraGestures) {
				if (!list.Contains(gesture))
					list.Add(gesture);
			}
			return list.ToArray();
		}
	}
}
