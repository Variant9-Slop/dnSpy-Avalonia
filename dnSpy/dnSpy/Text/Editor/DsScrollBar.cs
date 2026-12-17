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
using Avalonia.Controls.Primitives;

namespace dnSpy.Text.Editor {
	abstract class DsScrollBar : ScrollBar {
		protected override Type StyleKeyOverride => typeof(ScrollBar);

		protected DsScrollBar() {
			AllowAutoHide = false;
			Scroll += DsScrollBar_Scroll;
		}

		void DsScrollBar_Scroll(object? sender, ScrollEventArgs e) => OnScroll(e);

		protected abstract void OnScroll(ScrollEventArgs e);

		// Raised when the scroll bar is added to or removed from a window, or when its own IsVisible changes
		protected event EventHandler? IsVisibleInWindowChanged;

		protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
			base.OnAttachedToVisualTree(e);
			IsVisibleInWindowChanged?.Invoke(this, EventArgs.Empty);
		}

		protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
			base.OnDetachedFromVisualTree(e);
			IsVisibleInWindowChanged?.Invoke(this, EventArgs.Empty);
		}

		protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) {
			base.OnPropertyChanged(change);
			if (change.Property == IsVisibleProperty)
				IsVisibleInWindowChanged?.Invoke(this, EventArgs.Empty);
		}
	}
}
