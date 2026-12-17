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

using Avalonia;
using Avalonia.Controls;

namespace dnSpy.Controls {
	readonly struct Screen {
		/// <summary>
		/// true if we managed to get monitor info
		/// </summary>
		public bool IsValid => screen is not null;

		/// <summary>
		/// true if it's the primary monitor
		/// </summary>
		public bool IsPrimary => screen?.IsPrimary ?? false;

		/// <summary>
		/// Display monitor rectangle, expressed in virtual-screen coordinates.
		/// Note that if the monitor is not the primary display monitor, some of the rectangle's coordinates may be negative values.
		/// </summary>
		public Rect DisplayRect => screen?.Bounds.ToRect(1) ?? default;

		/// <summary>
		/// Work area rectangle of the display monitor, expressed in virtual-screen coordinates.
		/// Note that if the monitor is not the primary display monitor, some of the rectangle's coordinates may be negative values.
		/// </summary>
		public Rect WorkRect => screen?.WorkingArea.ToRect(1) ?? default;

		/// <summary>
		/// Gets the name of the device
		/// </summary>
		public string DeviceName => screen?.DisplayName ?? string.Empty;

		readonly Avalonia.Platform.Screen? screen;

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="o">Visual attached somewhere in a <see cref="TopLevel"/> or the <see cref="TopLevel"/> object itself</param>
		public Screen(Visual? o) {
			var topLevel = o is null ? null : TopLevel.GetTopLevel(o);
			screen = topLevel is null ? null : topLevel.Screens?.ScreenFromTopLevel(topLevel);
		}
	}
}
