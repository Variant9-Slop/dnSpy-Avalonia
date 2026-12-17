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

namespace WpfIconsToAvalonia {
	/// <summary>
	/// The icon uses something the converter doesn't know how to convert
	/// </summary>
	public sealed class WpfIconConversionException : Exception {
		/// <summary>
		/// 1-based line of the offending XML node, or 0 if unknown
		/// </summary>
		public int Line { get; }

		/// <summary>
		/// 1-based column of the offending XML node, or 0 if unknown
		/// </summary>
		public int Column { get; }

		public WpfIconConversionException(string message, int line, int column)
			: base(message) {
			Line = line;
			Column = column;
		}

		public WpfIconConversionException(string message, int line, int column, Exception innerException)
			: base(message, innerException) {
			Line = line;
			Column = column;
		}
	}
}
