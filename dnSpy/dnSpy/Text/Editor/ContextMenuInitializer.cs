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
using Avalonia.Controls;
using Avalonia.Controls.Primitives.PopupPositioning;
using dnSpy.Contracts.Menus;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor {
	sealed class ContextMenuInitializer : IContextMenuInitializer {
		readonly IAvaloniaTextView textView;

		public ContextMenuInitializer(IAvaloniaTextView textView) =>
			this.textView = textView ?? throw new ArgumentNullException(nameof(textView));

		public void Initialize(IMenuItemContext context, ContextMenu menu) {
			if (!TrySetPlacement(context, menu))
				ClearPlacementProperties(menu);
		}

		// Placement and offsets are the menu's own; the offsets are in the window's units, so they include the
		// view's zoom
		bool TrySetPlacement(IMenuItemContext context, ContextMenu menu) {
			if (!context.OpenedFromKeyboard)
				return false;

			var line = textView.Caret.ContainingTextViewLine;
			var zoom = textView.ZoomLevel / 100;
			menu.HorizontalOffset = Math.Min(Math.Max(0, textView.Caret.Right - textView.ViewportLeft), textView.ViewportWidth) * zoom;
			menu.VerticalOffset = Math.Min(Math.Max(0, line.TextBottom - textView.ViewportTop), textView.ViewportHeight) * zoom;
			menu.Placement = PlacementMode.AnchorAndGravity;
			menu.PlacementAnchor = PopupAnchor.TopLeft;
			menu.PlacementGravity = PopupGravity.BottomRight;
			menu.PlacementTarget = textView.VisualElement;
			menu.Closed += (s, e2) => ClearPlacementProperties(menu);
			return true;
		}

		static void ClearPlacementProperties(ContextMenu menu) {
			menu.ClearValue(ContextMenu.HorizontalOffsetProperty);
			menu.ClearValue(ContextMenu.VerticalOffsetProperty);
			menu.ClearValue(ContextMenu.PlacementProperty);
			menu.ClearValue(ContextMenu.PlacementAnchorProperty);
			menu.ClearValue(ContextMenu.PlacementGravityProperty);
			menu.ClearValue(ContextMenu.PlacementTargetProperty);
		}
	}
}
