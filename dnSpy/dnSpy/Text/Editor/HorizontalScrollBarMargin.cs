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
using System.ComponentModel.Composition;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using dnSpy.Contracts.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor {
	[Export(typeof(IAvaloniaTextViewMarginProvider))]
	[MarginContainer(PredefinedMarginNames.HorizontalScrollBarContainer)]
	[Name(PredefinedMarginNames.HorizontalScrollBar)]
	[ContentType(ContentTypes.Text)]
	[TextViewRole(PredefinedTextViewRoles.Interactive)]
	sealed class HorizontalScrollBarMarginProvider : IAvaloniaTextViewMarginProvider {
		public IAvaloniaTextViewMargin? CreateMargin(IAvaloniaTextViewHost wpfTextViewHost, IAvaloniaTextViewMargin marginContainer) =>
			new HorizontalScrollBarMargin(wpfTextViewHost);
	}

	sealed class HorizontalScrollBarMargin : DsScrollBar, IAvaloniaTextViewMargin {
		public bool Enabled => wpfTextViewHost.TextView.Options.IsHorizontalScrollBarEnabled();
		public double MarginSize => IsVisible ? Bounds.Height : 0;
		public Control VisualElement => this;
		bool IsWordWrap => (wpfTextViewHost.TextView.Options.WordWrapStyle() & WordWrapStyles.WordWrap) != 0;

		readonly IAvaloniaTextViewHost wpfTextViewHost;

		public HorizontalScrollBarMargin(IAvaloniaTextViewHost wpfTextViewHost) {
			this.wpfTextViewHost = wpfTextViewHost ?? throw new ArgumentNullException(nameof(wpfTextViewHost));
			IsVisibleInWindowChanged += HorizontalScrollBarMargin_IsVisibleInWindowChanged;
			wpfTextViewHost.TextView.Options.OptionChanged += Options_OptionChanged;
			VerticalAlignment = VerticalAlignment.Top;
			Orientation = Orientation.Horizontal;
			SmallChange = 12.0;
			Minimum = 0;
			UpdateVisibility();
		}

		void UpdateVisibility() => Visibility = Enabled ? ScrollBarVisibility.Visible : ScrollBarVisibility.Hidden;

		public ITextViewMargin? GetTextViewMargin(string marginName) =>
			StringComparer.OrdinalIgnoreCase.Equals(PredefinedMarginNames.HorizontalScrollBar, marginName) ? this : null;

		protected override void OnScroll(ScrollEventArgs e) {
			if (!Enabled)
				return;
			wpfTextViewHost.TextView.ViewportLeft = Value;
		}

		void Options_OptionChanged(object? sender, EditorOptionChangedEventArgs e) {
			if (e.OptionId == DefaultTextViewHostOptions.HorizontalScrollBarName)
				UpdateVisibility();
			else if (!Enabled) {
				// Ignore any other options
			}
			else if (e.OptionId == DefaultTextViewOptions.WordWrapStyleName) {
				IsEnabled = !IsWordWrap;
				UpdateMaximum();
			}
		}

		void HorizontalScrollBarMargin_IsVisibleInWindowChanged(object? sender, EventArgs e) {
			if (IsVisible) {
				RegisterEvents();
				IsEnabled = !IsWordWrap;
				LargeChange = wpfTextViewHost.TextView.ViewportWidth;
				ViewportSize = wpfTextViewHost.TextView.ViewportWidth;
				UpdateMaximum();
				Value = wpfTextViewHost.TextView.ViewportLeft;
			}
			else
				UnregisterEvents();
		}

		void TextView_LayoutChanged(object? sender, TextViewLayoutChangedEventArgs e) {
			LargeChange = wpfTextViewHost.TextView.ViewportWidth;
			ViewportSize = wpfTextViewHost.TextView.ViewportWidth;
			UpdateMaximum();
			Value = wpfTextViewHost.TextView.ViewportLeft;
		}

		void UpdateMaximum() => Maximum = IsWordWrap ? 0 : Math.Max(wpfTextViewHost.TextView.ViewportLeft, Math.Max(wpfTextViewHost.TextView.MaxTextRightCoordinate, wpfTextViewHost.TextView.Caret.Right) - wpfTextViewHost.TextView.ViewportWidth + WpfTextViewConstants.EXTRA_HORIZONTAL_SCROLLBAR_WIDTH);

		bool hasRegisteredEvents;
		void RegisterEvents() {
			if (hasRegisteredEvents)
				return;
			if (wpfTextViewHost.IsClosed)
				return;
			hasRegisteredEvents = true;
			wpfTextViewHost.TextView.LayoutChanged += TextView_LayoutChanged;
		}

		void UnregisterEvents() {
			hasRegisteredEvents = false;
			wpfTextViewHost.TextView.LayoutChanged -= TextView_LayoutChanged;
		}

		public void Dispose() {
			IsVisibleInWindowChanged -= HorizontalScrollBarMargin_IsVisibleInWindowChanged;
			wpfTextViewHost.TextView.Options.OptionChanged -= Options_OptionChanged;
			UnregisterEvents();
		}
	}
}
