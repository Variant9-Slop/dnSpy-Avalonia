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
using Avalonia.Media;

namespace dnSpy.Debugger.UI.Wpf {
	/// <summary>
	/// Recreates text blocks when the data changes. Most of the time the data is identical to the old data
	/// and we save CPU time.
	/// </summary>
	sealed class SmartTextBlock : ContentControl {
		// The background makes all of the control hit-testable, so its tool tip shows anywhere over it, also where it shows
		// no text
		static SmartTextBlock() => BackgroundProperty.OverrideDefaultValue<SmartTextBlock>(Brushes.Transparent);

		// A direct property: a styled property compares values with Equals() and would ignore a new instance
		// that is equal to the old one but has a different opacity
		public static readonly DirectProperty<SmartTextBlock, TextBlockContentInfo?> ContentInfoProperty =
			AvaloniaProperty.RegisterDirect<SmartTextBlock, TextBlockContentInfo?>(nameof(ContentInfo), o => o.ContentInfo, (o, v) => o.ContentInfo = v);

		static void ContentInfoProperty_PropertyChangedCallback(SmartTextBlock tb, TextBlockContentInfo? oldValue, TextBlockContentInfo? newValue) {
			if (oldValue == newValue) {
				if (oldValue!.Opacity == newValue!.Opacity)
					return;
				if (tb.Content is Control control) {
					if (newValue.Opacity == 1.0)
						control.ClearValue(OpacityProperty);
					else
						control.Opacity = newValue.Opacity;
					return;
				}
			}
			var newContent = newValue?.TextElementFactory.Create(newValue.ClassificationFormatMap, newValue.Text, newValue.Tags, newValue.TextElementFlags);
			if (newContent is not null && newValue!.Opacity != 1.0)
				newContent.Opacity = newValue.Opacity;
			tb.Content = newContent;
		}

		public TextBlockContentInfo? ContentInfo {
			get => contentInfo;
			set {
				VerifyAccess();
				var oldValue = contentInfo;
				if ((object?)oldValue == value)
					return;
				contentInfo = value;
				ContentInfoProperty_PropertyChangedCallback(this, oldValue, value);
				RaisePropertyChanged(ContentInfoProperty, oldValue, value);
			}
		}
		TextBlockContentInfo? contentInfo;
	}
}
