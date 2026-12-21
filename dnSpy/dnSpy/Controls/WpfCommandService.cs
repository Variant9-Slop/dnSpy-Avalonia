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
using System.ComponentModel.Composition;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Reactive;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Controls;
using dnSpy.ToolBars;

namespace dnSpy.Controls {
	[Export(typeof(IWpfCommandService))]
	sealed class WpfCommandService : IWpfCommandService {
		readonly Dictionary<Guid, WpfCommands> toWpfCommands;

		WpfCommandService() {
			toWpfCommands = new Dictionary<Guid, WpfCommands>();
			CommandInputTracker.Initialize();
		}

		public void Add(Guid guid, Control elem) {
			if (elem is null)
				throw new ArgumentNullException(nameof(elem));
			GetCommands(guid).Add(elem);
		}

		public void Remove(Guid guid, Control elem) {
			if (elem is null)
				throw new ArgumentNullException(nameof(elem));
			GetCommands(guid).Remove(elem);
		}

		IWpfCommands IWpfCommandService.GetCommands(Guid guid) => GetCommands(guid);
		WpfCommands GetCommands(Guid guid) {
			if (!toWpfCommands.TryGetValue(guid, out var c))
				toWpfCommands.Add(guid, c = new WpfCommands(guid));
			return c;
		}

		public bool CanExecute(FocusCommandId command, Control? target = null) {
			var start = target ?? CommandInputTracker.GetFocusTarget();
			return start is not null && ControlCommands.CanExecute(command, start);
		}

		public void Execute(FocusCommandId command, Control? target = null) {
			var start = target ?? CommandInputTracker.GetFocusTarget();
			if (start is not null)
				ControlCommands.Execute(command, start);
		}
	}

	/// <summary>
	/// Tracks the focused element for focus commands, raises <see cref="CommandRequery.Raise"/> after input and focus
	/// changes, and executes <see cref="FocusCommandId.BrowseBack"/> and <see cref="FocusCommandId.BrowseForward"/>
	/// when the mouse's back and forward buttons are released.
	/// </summary>
	/// <remarks>
	/// Menus and the toolbar take keyboard focus when they're used. While focus is inside them, focus commands start at
	/// the element that had focus before, and that element gets focus again when the main menu closes and before a
	/// menu item's command runs (<see cref="LeaveMenuMode"/>).
	/// </remarks>
	static class CommandInputTracker {
		static bool initialized;
		static WeakReference<Visual>? focusedElement;
		static WeakReference<Visual>? focusTarget;

		public static void Initialize() {
			if (initialized)
				return;
			initialized = true;
			// Once per event, after all handlers, wherever it was raised (also in popups)
			InputElement.GotFocusEvent.RouteFinished.Subscribe(new AnonymousObserver<RoutedEventArgs>(OnGotFocus));
			InputElement.LostFocusEvent.RouteFinished.Subscribe(new AnonymousObserver<RoutedEventArgs>(OnLostFocus));
			InputElement.KeyUpEvent.RouteFinished.Subscribe(new AnonymousObserver<RoutedEventArgs>(OnKeyUp));
			InputElement.PointerReleasedEvent.RouteFinished.Subscribe(new AnonymousObserver<RoutedEventArgs>(OnPointerReleased));
			MenuBase.ClosedEvent.AddClassHandler<Menu>(OnMenuClosed, RoutingStrategies.Bubble);
		}

		/// <summary>
		/// true if a menu or context menu has keyboard focus
		/// </summary>
		public static bool IsInMenuMode => TryGet(focusedElement) is Visual focused && IsInside<MenuBase>(focused);

		/// <summary>
		/// Gets the element that focus commands start at: the focused element, or if a menu or the toolbar has
		/// focus, the element that had focus before it
		/// </summary>
		public static Visual? GetFocusTarget() {
			var focused = TryGet(focusedElement);
			if (focused is not null && !IsInMenuOrToolBar(focused))
				return focused;
			if (TryGet(focusTarget) is Visual target && TopLevel.GetTopLevel(target) is not null)
				return target;
			return focused;
		}

		/// <summary>
		/// If a menu or context menu has keyboard focus, gives focus back to the element that had it before
		/// </summary>
		public static void LeaveMenuMode() {
			if (IsInMenuMode && TryGet(focusTarget) is InputElement target && TopLevel.GetTopLevel(target) is not null)
				target.Focus();
		}

		static Visual? TryGet(WeakReference<Visual>? weakRef) {
			if (weakRef is not null && weakRef.TryGetTarget(out var visual))
				return visual;
			return null;
		}

		static bool IsInside<T>(Visual visual) where T : class {
			for (ILogical? logical = visual; logical is not null; logical = logical.LogicalParent) {
				if (logical is T)
					return true;
			}
			return false;
		}

		static bool IsInMenuOrToolBar(Visual visual) => IsInside<MenuBase>(visual) || IsInside<DsToolBar>(visual);

		static void OnGotFocus(RoutedEventArgs e) {
			if (e.Source is Visual visual) {
				focusedElement = new WeakReference<Visual>(visual);
				if (!IsInMenuOrToolBar(visual))
					focusTarget = new WeakReference<Visual>(visual);
			}
			CommandRequery.Raise();
		}

		static void OnLostFocus(RoutedEventArgs e) {
			if (e is FocusChangedEventArgs { NewFocusedElement: null })
				focusedElement = null;
			CommandRequery.Raise();
		}

		static void OnKeyUp(RoutedEventArgs e) {
			if (e.Route == RoutingStrategies.Bubble)
				CommandRequery.Raise();
		}

		static void OnPointerReleased(RoutedEventArgs e) {
			if (e.Route != RoutingStrategies.Bubble || e is not PointerReleasedEventArgs args)
				return;
			CommandRequery.Raise();
			if (e.Handled || e.Source is not Visual source)
				return;
			FocusCommandId command;
			if (args.InitialPressMouseButton == MouseButton.XButton1)
				command = FocusCommandId.BrowseBack;
			else if (args.InitialPressMouseButton == MouseButton.XButton2)
				command = FocusCommandId.BrowseForward;
			else
				return;
			if (ControlCommands.Execute(command, source))
				e.Handled = true;
		}

		static void OnMenuClosed(Menu menu, RoutedEventArgs e) {
			if (e.Source == menu)
				LeaveMenuMode();
		}
	}
}
