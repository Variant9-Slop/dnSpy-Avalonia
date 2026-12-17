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
using Avalonia.Media.Immutable;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Controls;

namespace dnSpy.Hex.Editor {
	static class HexPopupHelper {
		const double maxHeightMultiplier = 0.8;
		const double maxWidthMultiplier = 0.8;

		// Without screen information (no window), popups aren't limited to a screen
		public static Rect GetScreenRect(WpfHexView wpfHexView) {
			var screen = new Screen(wpfHexView.VisualElement);
			return screen.IsValid ? screen.DisplayRect : new Rect(0, 0, double.PositiveInfinity, double.PositiveInfinity);
		}

		public static Size GetMaxSize(WpfHexView wpfHexView) {
			var screenRect = GetScreenRect(wpfHexView);
			var size = TransformFromDevice(wpfHexView, screenRect.Size);
			return new Size(size.Width * maxWidthMultiplier, size.Height * maxHeightMultiplier);
		}

		// The popup's content is the child of popupElement, which scales it like the hex view
		public static void SetScaleTransform(WpfHexView wpfHexView, LayoutTransformControl popupElement) {
			if (wpfHexView is null)
				return;
			var scale = wpfHexView.ZoomLevel / 100;
			popupElement.LayoutTransform = new ImmutableTransform(Matrix.CreateScale(scale, scale));

			var maxSize = GetMaxSize(wpfHexView);
			popupElement.MaxWidth = maxSize.Width * scale;
			popupElement.MaxHeight = maxSize.Height * scale;
		}

		static double GetRenderScaling(WpfHexView wpfHexView) => TopLevel.GetTopLevel(wpfHexView.VisualElement)?.RenderScaling ?? 1;

		public static Size TransformFromDevice(WpfHexView wpfHexView, Size size) {
			var zoomMultiplier = wpfHexView.ZoomLevel == 0 ? 1 : 100 / wpfHexView.ZoomLevel;
			var scaling = GetRenderScaling(wpfHexView);
			var width = size.Width / scaling * zoomMultiplier;
			var height = size.Height / scaling * zoomMultiplier;
			return new Size(width, height);
		}

		public static Size TransformToDevice(WpfHexView wpfHexView, Size size) {
			var zoomMultiplier = wpfHexView.ZoomLevel == 0 ? 1 : wpfHexView.ZoomLevel / 100;
			var scaling = GetRenderScaling(wpfHexView);
			var width = size.Width * scaling * zoomMultiplier;
			var height = size.Height * scaling * zoomMultiplier;
			return new Size(width, height);
		}

		// Returns the rectangle relative to the hex view's top left corner, in the units of popup offsets (the
		// window's, so the view's zoom is included)
		public static Rect TransformFromDevice(WpfHexView wpfHexView, Rect rect) {
			var scaling = GetRenderScaling(wpfHexView);
			var viewPoint = wpfHexView.VisualElement.PointToScreen(new Point(0, 0));
			return new Rect((rect.Left - viewPoint.X) / scaling, (rect.Top - viewPoint.Y) / scaling, rect.Width / scaling, rect.Height / scaling);
		}
	}
}
