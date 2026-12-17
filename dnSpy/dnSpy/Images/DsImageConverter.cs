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
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;
using dnSpy.Contracts.Images;

namespace dnSpy.Images {
	sealed class DsImageConverter : IMultiValueConverter {
		internal static IImageService? imageService;

		public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture) {
			Debug2.Assert(imageService is not null);
			if (values is null)
				throw new ArgumentNullException(nameof(values));
			bool b = values.Count == 7;
			Debug.Assert(b);
			if (!b)
				return null;
			// The bindings' values are unset until they've all been resolved
			foreach (var value in values) {
				if (value == AvaloniaProperty.UnsetValue)
					return AvaloniaProperty.UnsetValue;
			}

			var width = (double)values[0]!;
			var height = (double)values[1]!;
			var imageReference = (ImageReference)values[2]!;
			var backgroundColor = (Color?)values[3];
			var backgroundBrush = (IBrush?)values[4];
			var zoom = (double)values[5]!;
			var dpi = (double)values[6]!;

			var options = new ImageOptions {
				BackgroundColor = backgroundColor,
				BackgroundBrush = backgroundBrush,
				LogicalSize = new Size(width, height),
				Zoom = new Size(zoom, zoom),
				Dpi = new Size(dpi, dpi),
			};

			return imageService.GetImage(imageReference, options);
		}
	}
}
