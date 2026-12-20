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

namespace dnSpy.Debugger.ToolWindows.Exceptions {
	sealed partial class AddExceptionControl : UserControl {
		// true if the control and its ancestors are visible and it's in a window. It's updated when the control's own
		// IsVisible changes and when it's added to or removed from a window (the content of a tool window that isn't
		// shown isn't in a window), not when only an ancestor's IsVisible changes.
		public bool IsVisibleInWindow { get; private set; }

		// Raised when IsVisibleInWindow changes
		public event EventHandler? IsVisibleChanged;

		public AddExceptionControl() => InitializeComponent();

		protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) {
			base.OnPropertyChanged(change);
			if (change.Property == IsVisibleProperty)
				UpdateIsVisibleInWindow(IsEffectivelyVisible && TopLevel.GetTopLevel(this) is not null);
		}

		protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
			base.OnAttachedToVisualTree(e);
			UpdateIsVisibleInWindow(IsEffectivelyVisible && TopLevel.GetTopLevel(this) is not null);
		}

		protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
			base.OnDetachedFromVisualTree(e);
			UpdateIsVisibleInWindow(false);
		}

		void UpdateIsVisibleInWindow(bool value) {
			if (IsVisibleInWindow == value)
				return;
			IsVisibleInWindow = value;
			IsVisibleChanged?.Invoke(this, EventArgs.Empty);
		}
	}
}
