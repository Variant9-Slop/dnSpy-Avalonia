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
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Contracts.Text.Formatting {
	/// <summary>
	/// A formatted line of an <see cref="Editor.IAvaloniaTextView"/>
	/// </summary>
	public interface IAvaloniaTextViewLine : ITextViewLine {
		/// <summary>
		/// Gets the text run properties of the character at a position or null if there are none
		/// </summary>
		/// <param name="bufferPosition">Position</param>
		/// <returns></returns>
		TextRunProperties? GetCharacterFormatting(SnapshotPoint bufferPosition);

		/// <summary>
		/// Gets the visible area of the line
		/// </summary>
		Rect VisibleArea { get; }

		/// <summary>
		/// Gets the text lines that make up this line
		/// </summary>
		ReadOnlyCollection<TextLine> TextLines { get; }
	}
}
