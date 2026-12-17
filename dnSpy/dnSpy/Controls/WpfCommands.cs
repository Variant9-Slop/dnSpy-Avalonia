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
using System.Collections.Generic;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Input;
using dnSpy.Contracts.Controls;

namespace dnSpy.Controls {
	sealed class WpfCommands : IWpfCommands {
		readonly List<WeakReference> uiElements;
		readonly List<(FocusCommandId command, ICommand realCommand)> focusHandlers;
		readonly List<(ICommand command, KeyModifiers modifiers, Key key)> keyBindings;
		readonly HashSet<CMKKey> addedKeyModifiers;

		public Guid Guid => guid;
		readonly Guid guid;

		readonly struct CMKKey : IEquatable<CMKKey> {
			readonly ICommand command;
			readonly KeyModifiers modifiers;
			readonly Key key;

			public CMKKey(ICommand command, KeyModifiers modifiers, Key key) {
				this.command = command;
				this.modifiers = modifiers;
				this.key = key;
			}

			public bool Equals(CMKKey other) =>
				command == other.command && modifiers == other.modifiers && key == other.key;

			public override bool Equals(object? obj) {
				if (obj is CMKKey)
					return Equals((CMKKey)obj);
				return false;
			}

			public override int GetHashCode() =>
				(command?.GetHashCode() ?? 0) ^ modifiers.GetHashCode() ^ key.GetHashCode();
		}

		public WpfCommands(Guid guid) {
			this.guid = guid;
			uiElements = new List<WeakReference>();
			focusHandlers = new List<(FocusCommandId command, ICommand realCommand)>();
			keyBindings = new List<(ICommand command, KeyModifiers modifiers, Key key)>();
			addedKeyModifiers = new HashSet<CMKKey>();
		}

		IEnumerable<Control> UIElements {
			get {
				foreach (var r in uiElements) {
					if (r.Target is Control u)
						yield return u;
				}
			}
		}

		public void Add(Control elem) {
			if (elem is null)
				throw new ArgumentNullException(nameof(elem));
			uiElements.Add(new WeakReference(elem));
			foreach (var c in focusHandlers)
				ControlCommands.AddFocusHandler(elem, c.command, c.realCommand);
			foreach (var k in keyBindings)
				ControlCommands.AddKey(elem, k.command, k.modifiers, k.key);
		}

		public void Remove(Control elem) {
			if (elem is null)
				throw new ArgumentNullException(nameof(elem));
			for (int i = uiElements.Count - 1; i >= 0; i--) {
				var t = uiElements[i].Target;
				if (t == elem || t is null)
					uiElements.RemoveAt(i);
			}
		}

		void AddIfNotAdded(ICommand command, KeyModifiers modifiers, Key key) {
			var cmk = new CMKKey(command, modifiers, key);
			if (addedKeyModifiers.Contains(cmk))
				return;
			addedKeyModifiers.Add(cmk);
			keyBindings.Add((command, modifiers, key));
			foreach (var u in UIElements)
				ControlCommands.AddKey(u, command, modifiers, key);
		}

		public void Add(FocusCommandId command, ICommand realCommand) {
			focusHandlers.Add((command, realCommand));
			foreach (var u in UIElements)
				ControlCommands.AddFocusHandler(u, command, realCommand);
		}

		public void Add(ICommand command, KeyModifiers modifiers, Key key) {
			if (key != Key.None)
				AddIfNotAdded(command, modifiers, key);
		}
	}
}
