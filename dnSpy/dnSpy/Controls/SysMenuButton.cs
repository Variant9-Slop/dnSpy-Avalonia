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

using Avalonia.Controls;
using Avalonia.Input;

namespace dnSpy.Controls {
	sealed class SysMenuButton : Button {
		ContextMenu? menu;

		protected override void OnPointerPressed(PointerPressedEventArgs e) {
			if (e.ClickCount == 2 && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) {
				(TopLevel.GetTopLevel(this) as Window)?.Close();
				e.Handled = true;
				return;
			}
			// This press also closes the menu, but only after this method returns. The base class would turn it into a
			// click, which would open the menu again.
			if (menu?.IsOpen == true && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) {
				e.Handled = true;
				return;
			}
			base.OnPointerPressed(e);
		}

		protected override void OnClick() {
			base.OnClick();
			if (TopLevel.GetTopLevel(this) is Window window)
				menu = SystemMenu.Open(window, this, PlacementMode.BottomEdgeAlignedLeft);
		}
	}
}
