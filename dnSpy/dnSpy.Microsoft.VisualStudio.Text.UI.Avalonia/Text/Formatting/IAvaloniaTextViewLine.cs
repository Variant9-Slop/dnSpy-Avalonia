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

using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Media.TextFormatting;

namespace Microsoft.VisualStudio.Text.Formatting {
	/// <summary>
	/// A text view line formatted with Avalonia's text formatter
	/// </summary>
	public interface IAvaloniaTextViewLine : ITextViewLine {
		/// <summary>
		/// Gets the formatting of the character at <paramref name="bufferPosition"/>
		/// </summary>
		/// <param name="bufferPosition">Position in the text buffer, it must be inside this line</param>
		/// <returns>The run properties of the text run containing the position, or null if the position isn't covered by a text run (eg. it's in an adornment)</returns>
		TextRunProperties GetCharacterFormatting(SnapshotPoint bufferPosition);

		/// <summary>
		/// Gets the visible area of the view, in the view's coordinates, that this line was last laid out for
		/// </summary>
		Rect VisibleArea { get; }

		/// <summary>
		/// Gets the formatted text lines of this line. There's more than one if the line is word wrapped.
		/// </summary>
		ReadOnlyCollection<TextLine> TextLines { get; }
	}
}
