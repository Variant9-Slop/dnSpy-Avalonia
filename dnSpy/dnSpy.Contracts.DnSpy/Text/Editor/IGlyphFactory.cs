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

using Avalonia.Controls;
using dnSpy.Contracts.Text.Formatting;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// Creates glyphs shown in the glyph margin
	/// </summary>
	public interface IGlyphFactory {
		/// <summary>
		/// Creates a glyph or returns null
		/// </summary>
		/// <param name="line">Line the glyph is shown on</param>
		/// <param name="tag">Tag</param>
		/// <returns></returns>
		Control? GenerateGlyph(IAvaloniaTextViewLine line, IGlyphTag tag);
	}
}
