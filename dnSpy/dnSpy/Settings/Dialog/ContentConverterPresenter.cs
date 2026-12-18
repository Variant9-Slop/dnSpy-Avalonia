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
using Avalonia.Controls.Presenters;

namespace dnSpy.Settings.Dialog {
	sealed class ContentConverterPresenter : ContentPresenter {
		public static readonly StyledProperty<object?> OwnerControlProperty =
			AvaloniaProperty.Register<ContentConverterPresenter, object?>(nameof(OwnerControl));

		public object? OwnerControl {
			get => GetValue(OwnerControlProperty);
			set => SetValue(OwnerControlProperty, value);
		}

		public static readonly StyledProperty<IContentConverter?> ContentConverterProperty =
			AvaloniaProperty.Register<ContentConverterPresenter, IContentConverter?>(nameof(ContentConverter));

		public IContentConverter? ContentConverter {
			get => GetValue(ContentConverterProperty);
			set => SetValue(ContentConverterProperty, value);
		}

		public static readonly StyledProperty<int> ContentConverterVersionProperty =
			AvaloniaProperty.Register<ContentConverterPresenter, int>(nameof(ContentConverterVersion), ContentConverterProperties.DefaultContentConverterVersion);

		public int ContentConverterVersion {
			get => GetValue(ContentConverterVersionProperty);
			set => SetValue(ContentConverterVersionProperty, value);
		}

		public static readonly StyledProperty<object?> TextProperty =
			AvaloniaProperty.Register<ContentConverterPresenter, object?>(nameof(Text));

		public object? Text {
			get => GetValue(TextProperty);
			set => SetValue(TextProperty, value);
		}

		protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) {
			base.OnPropertyChanged(change);
			if (change.Property == OwnerControlProperty || change.Property == ContentConverterProperty || change.Property == ContentConverterVersionProperty)
				UpdateContent();
			else if (change.Property == TextProperty)
				UpdateContent(change.NewValue);
		}

		void UpdateContent() => UpdateContent(Text);
		void UpdateContent(object? value) =>
			Content = CreateContent(value);

		object? CreateContent(object? value) {
			var ownerControl = OwnerControl;
			if (ownerControl is null)
				return value;
			var converter = ContentConverter;
			if (converter is null)
				return value;
			return converter.Convert(value, ownerControl);
		}
	}
}
