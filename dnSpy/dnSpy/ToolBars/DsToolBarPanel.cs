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
using Avalonia;
using Avalonia.Controls;

namespace dnSpy.ToolBars {
	/// <summary>
	/// Items panel of <see cref="DsToolBar"/>: arranges the items in one row. If an item doesn't fit, it and all items
	/// after it are hidden.
	/// </summary>
	sealed class DsToolBarPanel : Panel {
		int firstHiddenIndex;

		public DsToolBarPanel() => ClipToBounds = true;

		protected override Size MeasureOverride(Size availableSize) {
			var children = Children;
			var layoutSlotSize = availableSize.WithWidth(double.PositiveInfinity);
			double width = 0, height = 0;
			firstHiddenIndex = children.Count;
			for (int i = 0; i < children.Count; i++) {
				var child = children[i];
				child.Measure(layoutSlotSize);
				var childSize = child.DesiredSize;
				if (i < firstHiddenIndex && width + childSize.Width > availableSize.Width)
					firstHiddenIndex = i;
				if (i < firstHiddenIndex)
					width += childSize.Width;
				// Hidden items still count, so a toolbar with all its items hidden keeps its height
				height = Math.Max(height, childSize.Height);
			}
			return new Size(width, height);
		}

		protected override Size ArrangeOverride(Size finalSize) {
			var children = Children;
			double x = 0;
			for (int i = 0; i < children.Count; i++) {
				var child = children[i];
				var childSize = child.DesiredSize;
				if (i < firstHiddenIndex) {
					child.Arrange(new Rect(x, 0, childSize.Width, Math.Max(finalSize.Height, childSize.Height)));
					x += childSize.Width;
				}
				else {
					// Outside of the panel, which clips it
					child.Arrange(new Rect(finalSize.Width, 0, childSize.Width, childSize.Height));
				}
			}
			return finalSize;
		}
	}
}
