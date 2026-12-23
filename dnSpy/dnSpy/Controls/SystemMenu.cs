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
using dnSpy.Properties;

namespace dnSpy.Controls {
	/// <summary>
	/// The window menu of dnSpy's own caption row
	/// </summary>
	static class SystemMenu {
		public static ContextMenu Open(Window window, Control placementTarget, PlacementMode placement) {
			var menu = new ContextMenu {
				Placement = placement,
				ItemsSource = new Control[] {
					CreateMenuItem(dnSpy_Resources.Window_Restore, window.WindowState != WindowState.Normal, () => window.WindowState = WindowState.Normal),
					CreateMenuItem(dnSpy_Resources.Window_Minimize, window.CanMinimize, () => window.WindowState = WindowState.Minimized),
					CreateMenuItem(dnSpy_Resources.Window_Maximize, window.CanMaximize && window.WindowState != WindowState.Maximized, () => window.WindowState = WindowState.Maximized),
					new Separator(),
					CreateMenuItem(dnSpy_Resources.Window_Close, true, window.Close),
				},
			};
			menu.Open(placementTarget);
			return menu;
		}

		static MenuItem CreateMenuItem(string header, bool isEnabled, Action action) {
			var item = new MenuItem { Header = header, IsEnabled = isEnabled };
			item.Click += (s, e) => action();
			return item;
		}
	}
}
