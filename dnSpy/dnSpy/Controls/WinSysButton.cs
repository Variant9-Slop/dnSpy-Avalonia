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
using Avalonia;
using Avalonia.Controls;

namespace dnSpy.Controls {
	enum WinSysType {
		Minimize,
		Maximize,
		Restore,
		Close,
	}

	sealed class WinSysButton : TabButton {
		public static readonly StyledProperty<WinSysType> WinSysTypeProperty =
			AvaloniaProperty.Register<WinSysButton, WinSysType>(nameof(WinSysType));

		public WinSysType WinSysType {
			get => GetValue(WinSysTypeProperty);
			set => SetValue(WinSysTypeProperty, value);
		}

		protected override void OnClick() {
			base.OnClick();
			if (TopLevel.GetTopLevel(this) is not Window window)
				return;

			switch (WinSysType) {
			case WinSysType.Minimize:
				window.WindowState = WindowState.Minimized;
				break;

			case WinSysType.Maximize:
				window.WindowState = WindowState.Maximized;
				break;

			case WinSysType.Restore:
				window.WindowState = WindowState.Normal;
				break;

			case WinSysType.Close:
				window.Close();
				break;

			default:
				throw new ArgumentException("Invalid WinSysType");
			}
		}
	}
}
