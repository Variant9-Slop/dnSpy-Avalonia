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
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Settings;

namespace dnSpy.MainApp {
	sealed class SavedWindowState {
		// Position in physical pixels, size in device independent units
		public Rect Bounds;
		public bool IsFullScreen;
		public WindowState WindowState;

		public SavedWindowState() {
		}

		public SavedWindowState(MetroWindow window, Rect normalBounds) {
			Bounds = normalBounds;
			IsFullScreen = window.IsFullScreen;
			// Full screen is saved in IsFullScreen; WindowState only holds Normal or Maximized
			WindowState = window.WindowState == WindowState.FullScreen ? WindowState.Normal : window.WindowState;
		}

		public SavedWindowState Write(ISettingsSection section) {
			section.Attribute(nameof(Bounds), string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3}", Bounds.X, Bounds.Y, Bounds.Width, Bounds.Height));
			section.Attribute(nameof(IsFullScreen), IsFullScreen);
			section.Attribute(nameof(WindowState), WindowState);
			return this;
		}

		public SavedWindowState Read(ISettingsSection section) {
			Bounds = TryParseRect(section.Attribute<string>(nameof(Bounds))) ?? default;
			IsFullScreen = section.Attribute<bool?>(nameof(IsFullScreen)) ?? false;
			WindowState = section.Attribute<WindowState?>(nameof(WindowState)) ?? WindowState.Normal;
			return this;
		}

		// Rect has no type converter, so the bounds are saved as a string: "x,y,width,height"
		static Rect? TryParseRect(string? s) {
			if (s is null)
				return null;
			try {
				return Rect.Parse(s);
			}
			catch (FormatException) {
				return null;
			}
		}
	}

	sealed class SavedWindowStateRestorer {
		readonly MetroWindow window;
		readonly SavedWindowState settings;
		readonly Rect defaultWindowLocation;

		// The window's bounds in the normal state (position in physical pixels, size in device independent units),
		// updated while it's in that state
		public Rect NormalBounds => normalBounds;
		Rect normalBounds;

		public SavedWindowStateRestorer(MetroWindow window, SavedWindowState settings, Rect defaultWindowLocation) {
			this.window = window;
			this.settings = settings;
			this.defaultWindowLocation = defaultWindowLocation;
			InitializeBounds();
			// On X11, a state that's set while the window is being shown can overwrite the window manager's, and Avalonia
			// then takes the focused window for an inactive one.
			if (!settings.IsFullScreen)
				window.WindowState = settings.WindowState;
			window.IsFullScreen = settings.IsFullScreen;
			window.Opened += Window_Opened;
			// When the window is maximized, Windows reports its new position and size before its new state
			window.PositionChanged += (s, e) => Dispatcher.UIThread.Post(UpdateNormalBounds);
			window.Resized += (s, e) => Dispatcher.UIThread.Post(UpdateNormalBounds);
		}

		void Window_Opened(object? sender, EventArgs e) {
			window.Opened -= Window_Opened;
			UpdateNormalBounds();
		}

		void UpdateNormalBounds() {
			if (window.WindowState == WindowState.Normal)
				normalBounds = new Rect(window.Position.X, window.Position.Y, window.ClientSize.Width, window.ClientSize.Height);
		}

		void InitializeBounds() {
			if (settings.Bounds == default) {
				window.Height = defaultWindowLocation.Height;
				window.Width = defaultWindowLocation.Width;
			}
			else {
				var rect = GetSavedWindowSettings() ?? defaultWindowLocation;
				window.Position = new PixelPoint((int)rect.X, (int)rect.Y);
				window.Height = rect.Height;
				window.Width = rect.Width;
				normalBounds = rect;
			}
		}

		Rect? GetSavedWindowSettings() {
			var savedBounds = settings.Bounds;
			if (savedBounds == default)
				return null;

			const int MIN_WIDTH = 50, MIN_HEIGHT = 50;
			foreach (var screen in window.Screens.All) {
				var rect = new PixelRect((int)savedBounds.X, (int)savedBounds.Y, (int)savedBounds.Width, (int)savedBounds.Height);
				rect = rect.Intersect(screen.Bounds);
				if (rect.Height >= MIN_HEIGHT && rect.Width >= MIN_WIDTH)
					return savedBounds;
			}

			return null;
		}
	}
}
