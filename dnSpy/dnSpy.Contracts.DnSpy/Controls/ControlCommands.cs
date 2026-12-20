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
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace dnSpy.Contracts.Controls {
	/// <summary>
	/// Key bindings and focus command handlers stored on a control. They live as long as the control: the control
	/// isn't kept alive by them.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A control with registrations handles <see cref="InputElement.KeyDownEvent"/> when it bubbles up to it, so a
	/// focused child (eg. a <see cref="TextBox"/>) sees the key first and stops it by handling it. The control's key
	/// bindings are matched first, then the key gestures of its focus commands
	/// (<see cref="FocusCommandIdExtensions.GetKeyGestures(FocusCommandId, PlatformHotkeyConfiguration)"/>). Among the
	/// registrations that match, the first one (in the order they were added) that can execute runs: a key binding's
	/// command, or for a focus command the walk of <see cref="Execute(FocusCommandId, Visual)"/> starting at the
	/// control. The key is handled if any registration matched, even if none could execute.
	/// </para>
	/// <para>
	/// Commands are called with the control they were registered on as the parameter.
	/// </para>
	/// </remarks>
	public static class ControlCommands {
		static readonly ConditionalWeakTable<Control, Registrations> registrationsTable = new ConditionalWeakTable<Control, Registrations>();

		sealed class Registrations {
			public readonly List<(KeyGesture gesture, ICommand command)> Keys = new List<(KeyGesture gesture, ICommand command)>();
			public readonly List<(FocusCommandId id, ICommand command)> FocusHandlers = new List<(FocusCommandId id, ICommand command)>();
			readonly Control control;

			public Registrations(Control control) {
				this.control = control;
				control.AddHandler(InputElement.KeyDownEvent, OnKeyDown, RoutingStrategies.Bubble);
			}

			void OnKeyDown(object? sender, KeyEventArgs e) {
				if (e.Handled)
					return;
				bool matched = false;
				foreach (var (gesture, command) in Keys.ToArray()) {
					if (!gesture.Matches(e))
						continue;
					matched = true;
					if (command.CanExecute(control)) {
						command.Execute(control);
						e.Handled = true;
						return;
					}
				}
				var hotkeys = Application.Current?.PlatformSettings?.HotkeyConfiguration;
				if (hotkeys is not null) {
					var tried = new HashSet<FocusCommandId>();
					foreach (var (id, _) in FocusHandlers.ToArray()) {
						if (!tried.Add(id) || !Matches(id.GetKeyGestures(hotkeys), e))
							continue;
						matched = true;
						if (Execute(id, control))
							break;
					}
				}
				if (matched)
					e.Handled = true;
			}

			static bool Matches(IReadOnlyList<KeyGesture> gestures, KeyEventArgs e) {
				foreach (var gesture in gestures) {
					if (gesture.Matches(e))
						return true;
				}
				return false;
			}
		}

		static Registrations GetOrCreate(Control control) =>
			registrationsTable.GetValue(control ?? throw new ArgumentNullException(nameof(control)), c => new Registrations(c));

		/// <summary>
		/// Adds a key binding. A command and key combination that has already been added to the control is ignored.
		/// </summary>
		/// <param name="control">Control</param>
		/// <param name="command">Gets called when the key combination is pressed</param>
		/// <param name="modifiers">Modifiers</param>
		/// <param name="key">Key, ignored if it's <see cref="Key.None"/></param>
		public static void AddKey(Control control, ICommand command, KeyModifiers modifiers, Key key) {
			if (command is null)
				throw new ArgumentNullException(nameof(command));
			if (key == Key.None)
				return;
			var keys = GetOrCreate(control).Keys;
			var gesture = new KeyGesture(key, modifiers);
			foreach (var k in keys) {
				if (k.command == command && k.gesture.Equals(gesture))
					return;
			}
			keys.Add((gesture, command));
		}

		/// <summary>
		/// Removes a key binding added by <see cref="AddKey(Control, ICommand, KeyModifiers, Key)"/>
		/// </summary>
		/// <param name="control">Control</param>
		/// <param name="command">Command</param>
		/// <param name="modifiers">Modifiers</param>
		/// <param name="key">Key</param>
		public static void RemoveKey(Control control, ICommand command, KeyModifiers modifiers, Key key) {
			if (control is null)
				throw new ArgumentNullException(nameof(control));
			if (!registrationsTable.TryGetValue(control, out var registrations))
				return;
			var gesture = new KeyGesture(key, modifiers);
			registrations.Keys.RemoveAll(k => k.command == command && k.gesture.Equals(gesture));
		}

		/// <summary>
		/// Checks whether a key binding added by <see cref="AddKey(Control, ICommand, KeyModifiers, Key)"/> matches the key
		/// and its command can execute
		/// </summary>
		/// <param name="control">Control</param>
		/// <param name="e">Key event</param>
		/// <returns><see langword="true"/> if a key binding of <paramref name="control"/> would execute</returns>
		internal static bool CanExecuteKey(Control control, KeyEventArgs e) {
			if (!registrationsTable.TryGetValue(control, out var registrations))
				return false;
			foreach (var (gesture, command) in registrations.Keys) {
				if (gesture.Matches(e) && command.CanExecute(control))
					return true;
			}
			return false;
		}

		/// <summary>
		/// Adds a handler of a focus command. A control can have several handlers of the same focus command; the
		/// first one that can execute runs.
		/// </summary>
		/// <param name="control">Control</param>
		/// <param name="command">Focus command</param>
		/// <param name="handler">Handles <paramref name="command"/></param>
		public static void AddFocusHandler(Control control, FocusCommandId command, ICommand handler) {
			if (handler is null)
				throw new ArgumentNullException(nameof(handler));
			GetOrCreate(control).FocusHandlers.Add((command, handler));
		}

		/// <summary>
		/// Checks whether a focus command can execute: walks from <paramref name="start"/> up the visual tree to the
		/// first control with a handler of <paramref name="command"/> that can execute. A <see cref="TextBox"/> without
		/// such a handler answers <see cref="FocusCommandId.Copy"/>, <see cref="FocusCommandId.Cut"/>,
		/// <see cref="FocusCommandId.Paste"/> and <see cref="FocusCommandId.SelectAll"/> itself and ends the walk.
		/// </summary>
		/// <param name="command">Focus command</param>
		/// <param name="start">Element to start at</param>
		/// <returns><see langword="true"/> if a handler or a text box can execute the command</returns>
		public static bool CanExecute(FocusCommandId command, Visual start) => Walk(command, start, execute: false);

		/// <summary>
		/// Executes a focus command with the first handler found as in <see cref="CanExecute(FocusCommandId, Visual)"/>
		/// </summary>
		/// <param name="command">Focus command</param>
		/// <param name="start">Element to start at</param>
		/// <returns><see langword="true"/> if a handler or a text box executed the command</returns>
		public static bool Execute(FocusCommandId command, Visual start) => Walk(command, start, execute: true);

		static bool Walk(FocusCommandId command, Visual start, bool execute) {
			if (start is null)
				throw new ArgumentNullException(nameof(start));
			for (var visual = start; visual is not null; visual = visual.GetVisualParent()) {
				if (visual is not Control control)
					continue;
				if (registrationsTable.TryGetValue(control, out var registrations)) {
					foreach (var (id, handler) in registrations.FocusHandlers.ToArray()) {
						if (id != command || !handler.CanExecute(control))
							continue;
						if (execute)
							handler.Execute(control);
						return true;
					}
				}
				if (control is TextBox textBox && IsTextBoxCommand(command))
					return ExecuteTextBoxCommand(textBox, command, execute);
			}
			return false;
		}

		static bool IsTextBoxCommand(FocusCommandId command) =>
			command == FocusCommandId.Copy || command == FocusCommandId.Cut ||
			command == FocusCommandId.Paste || command == FocusCommandId.SelectAll;

		static bool ExecuteTextBoxCommand(TextBox textBox, FocusCommandId command, bool execute) {
			switch (command) {
			case FocusCommandId.Copy:
				if (!textBox.CanCopy)
					return false;
				if (execute)
					textBox.Copy();
				return true;
			case FocusCommandId.Cut:
				if (!textBox.CanCut)
					return false;
				if (execute)
					textBox.Cut();
				return true;
			case FocusCommandId.Paste:
				if (!textBox.CanPaste)
					return false;
				if (execute)
					textBox.Paste();
				return true;
			case FocusCommandId.SelectAll:
				if (!textBox.IsEffectivelyEnabled)
					return false;
				if (execute)
					textBox.SelectAll();
				return true;
			default:
				throw new ArgumentOutOfRangeException(nameof(command));
			}
		}
	}
}
