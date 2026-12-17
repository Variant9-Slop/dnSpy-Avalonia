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
using Avalonia.Input;

namespace dnSpy.Tabs {
	// The tab control of a tab group. Items are added without selecting them; the first item is selected when the
	// containers are prepared, if nothing has been selected by then (so a restored tab group doesn't show its first
	// tab before the saved one). Ctrl+Tab, Ctrl+Shift+Tab, Home and End select the next, previous, first and last tab
	// when the focused element (the tab content included) doesn't handle the key.
	sealed class DsTabControl : TabControl {
		protected override Type StyleKeyOverride => typeof(TabControl);

		public DsTabControl() => SelectionMode = SelectionMode.Single;

		protected override void ContainerForItemPreparedOverride(Control container, object? item, int index) {
			base.ContainerForItemPreparedOverride(container, item, index);
			if (SelectedIndex < 0 && ItemCount > 0)
				SelectedIndex = 0;
		}

		protected override void OnKeyDown(KeyEventArgs e) {
			int direction = 0;
			int startIndex = -1;
			switch (e.Key) {
			case Key.Tab:
				if ((e.KeyModifiers & KeyModifiers.Control) != 0) {
					startIndex = SelectedIndex;
					direction = (e.KeyModifiers & KeyModifiers.Shift) != 0 ? -1 : 1;
				}
				break;
			case Key.Home:
				direction = 1;
				startIndex = -1;
				break;
			case Key.End:
				direction = -1;
				startIndex = ItemCount;
				break;
			}

			int nextIndex = FindNextTabItem(startIndex, direction);
			if (nextIndex >= 0 && nextIndex != SelectedIndex) {
				SelectedIndex = nextIndex;
				e.Handled = true;
			}

			if (!e.Handled)
				base.OnKeyDown(e);
		}

		int FindNextTabItem(int startIndex, int direction) {
			if (direction == 0)
				return -1;
			int count = ItemCount;
			int index = startIndex;
			for (int i = 0; i < count; i++) {
				index += direction;
				if (index >= count)
					index = 0;
				else if (index < 0)
					index = count - 1;
				if (ContainerFromIndex(index) is TabItem tabItem && tabItem.IsEnabled && tabItem.IsVisible)
					return index;
			}
			return -1;
		}
	}
}
