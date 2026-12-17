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
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;

namespace dnSpy.Text.Editor {
	/// <summary>
	/// Converts a zoom level (a percentage, eg. 100.0) to the text shown in a zoom combo box (eg. "100 %") and back
	/// </summary>
	sealed class ZoomLevelConverter : IValueConverter {
		public object? Convert(object? value, Type targetType, object? parameter, CultureInfo? culture) {
			if (culture is null)
				throw new ArgumentNullException(nameof(culture));
			if (value is null)
				return AvaloniaProperty.UnsetValue;
			return string.Format(culture, "{0:F0} " + culture.NumberFormat.PercentSymbol, value);
		}

		// Returns the zoom level, or null if the text isn't a number. The number is parsed with the current culture.
		public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo? culture) {
			if (culture is null)
				throw new ArgumentNullException(nameof(culture));
			if (value is not string text)
				return null;
			text = text.Replace(culture.NumberFormat.PercentSymbol, string.Empty).Trim();
			if (double.TryParse(text, out var zoomLevel))
				return zoomLevel;
			return null;
		}
	}
}
