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
using dnSpy.Controls;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor {
	static class PopupHelper {
		const double maxHeightMultiplier = 0.8;
		const double maxWidthMultiplier = 0.8;

		// Without screen information (no window), popups aren't limited to a screen
		public static Rect GetScreenRect(IAvaloniaTextView wpfTextView) {
			var screen = new Screen(wpfTextView.VisualElement);
			return screen.IsValid ? screen.DisplayRect : new Rect(0, 0, double.PositiveInfinity, double.PositiveInfinity);
		}

		public static Size GetMaxSize(IAvaloniaTextView wpfTextView) {
			var screenRect = GetScreenRect(wpfTextView);
			var size = TransformFromDevice(wpfTextView, screenRect.Size);
			return new Size(size.Width * maxWidthMultiplier, size.Height * maxHeightMultiplier);
		}

		// The popup's content is the child of popupElement, which scales it like the text view
		public static void SetScaleTransform(IAvaloniaTextView? wpfTextView, LayoutTransformControl popupElement) {
			if (wpfTextView is null)
				return;
			var scale = wpfTextView.ZoomLevel / 100;
			popupElement.LayoutTransform = new ImmutableTransform(Matrix.CreateScale(scale, scale));

			var maxSize = GetMaxSize(wpfTextView);
			popupElement.MaxWidth = maxSize.Width * scale;
			popupElement.MaxHeight = maxSize.Height * scale;
		}

		static double GetRenderScaling(IAvaloniaTextView wpfTextView) => TopLevel.GetTopLevel(wpfTextView.VisualElement)?.RenderScaling ?? 1;

		public static Size TransformFromDevice(IAvaloniaTextView wpfTextView, Size size) {
			var zoomMultiplier = wpfTextView.ZoomLevel == 0 ? 1 : 100 / wpfTextView.ZoomLevel;
			var scaling = GetRenderScaling(wpfTextView);
			var width = size.Width / scaling * zoomMultiplier;
			var height = size.Height / scaling * zoomMultiplier;
			return new Size(width, height);
		}

		public static Size TransformToDevice(IAvaloniaTextView wpfTextView, Size size) {
			var zoomMultiplier = wpfTextView.ZoomLevel == 0 ? 1 : wpfTextView.ZoomLevel / 100;
			var scaling = GetRenderScaling(wpfTextView);
			var width = size.Width * scaling * zoomMultiplier;
			var height = size.Height * scaling * zoomMultiplier;
			return new Size(width, height);
		}

		// Returns the rectangle relative to the text view's top left corner, in the units of popup offsets (the
		// window's, so the view's zoom is included)
		public static Rect TransformFromDevice(IAvaloniaTextView wpfTextView, Rect rect) {
			var scaling = GetRenderScaling(wpfTextView);
			var viewPoint = wpfTextView.VisualElement.PointToScreen(new Point(0, 0));
			return new Rect((rect.Left - viewPoint.X) / scaling, (rect.Top - viewPoint.Y) / scaling, rect.Width / scaling, rect.Height / scaling);
		}
	}
}
