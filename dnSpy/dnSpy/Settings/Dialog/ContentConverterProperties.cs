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

namespace dnSpy.Settings.Dialog {
	/// <summary>
	/// Attached properties bound to eg. <see cref="ContentConverterPresenter"/>'s corresponding properties
	/// to make highlighting of searched text visible in checkboxes, labels, etc.
	/// </summary>
	static class ContentConverterProperties {
		// This is the interface that converts the input text to highlighted text
		public static readonly AttachedProperty<IContentConverter?> ContentConverterProperty =
			AvaloniaProperty.RegisterAttached<AvaloniaObject, IContentConverter?>("ContentConverter", typeof(ContentConverterProperties), null, inherits: true);
		public static IContentConverter? GetContentConverter(AvaloniaObject depo) => depo.GetValue(ContentConverterProperty);
		public static void SetContentConverter(AvaloniaObject depo, IContentConverter? value) => depo.SetValue(ContentConverterProperty, value);

		// This value gets changed (eg. incremented) whenever we want Convert() to be called again
		public static readonly AttachedProperty<int> ContentConverterVersionProperty =
			AvaloniaProperty.RegisterAttached<AvaloniaObject, int>("ContentConverterVersion", typeof(ContentConverterProperties), DefaultContentConverterVersion, inherits: true);
		public static int GetContentConverterVersion(AvaloniaObject depo) => depo.GetValue(ContentConverterVersionProperty);
		public static void SetContentConverterVersion(AvaloniaObject depo, int value) => depo.SetValue(ContentConverterVersionProperty, value);

		public const int DefaultContentConverterVersion = -1;
	}
}
