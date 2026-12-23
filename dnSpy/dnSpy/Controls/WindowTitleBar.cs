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
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Input;

namespace dnSpy.Controls {
	/// <summary>
	/// The caption row of a window. It moves the window, maximizes or restores it with a double click and opens the
	/// window menu with a right click.
	/// </summary>
	/// <remarks>
	/// On Windows it has the <see cref="WindowDecorationsElementRole.TitleBar"/> role, so it's a real caption and Windows
	/// does all that, except for the menu: the right click goes to Avalonia and Windows doesn't show its own menu.
	/// While a popup is open, Avalonia's layer that closes it covers the caption, and the left click gets here as well.
	/// On X11 and Wayland, Avalonia starts moving the window when an element with that role is pressed and doesn't raise
	/// the event, so there would be no double click; the pointer is handled here instead.
	/// </remarks>
	sealed class WindowTitleBar : Panel {
		public WindowTitleBar() {
			if (OperatingSystem.IsWindows())
				WindowDecorationProperties.SetElementRole(this, WindowDecorationsElementRole.TitleBar);
		}

		protected override void OnPointerPressed(PointerPressedEventArgs e) {
			base.OnPointerPressed(e);
			if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed || TopLevel.GetTopLevel(this) is not Window window)
				return;
			if (e.ClickCount == 2) {
				if (window.CanMaximize)
					window.WindowState = window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
			}
			else
				window.BeginMoveDrag(e);
			e.Handled = true;
		}

		protected override void OnPointerReleased(PointerReleasedEventArgs e) {
			base.OnPointerReleased(e);
			if (e.InitialPressMouseButton != MouseButton.Right || TopLevel.GetTopLevel(this) is not Window window)
				return;
			SystemMenu.Open(window, this, PlacementMode.Pointer);
			e.Handled = true;
		}
	}
}
