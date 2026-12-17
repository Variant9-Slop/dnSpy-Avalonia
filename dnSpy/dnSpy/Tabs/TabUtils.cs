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

using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;

namespace dnSpy.Tabs {
	static class TabUtils {
		public static void SetStyle(this StyledElement elem, object obj) {
			if (obj is ControlTheme theme) {
				elem.Theme = theme;
				return;
			}

			if (obj is not null) {
				elem.Bind(StyledElement.ThemeProperty, elem.GetResourceObservable(obj));
				return;
			}

			Debug.Fail("Couldn't set style");
		}

		// Visible and shown: the element and its ancestors are visible, and it's in a window or popup
		public static bool IsVisible(Visual visual) => visual.IsEffectivelyVisible && TopLevel.GetTopLevel(visual) is not null;
	}
}
