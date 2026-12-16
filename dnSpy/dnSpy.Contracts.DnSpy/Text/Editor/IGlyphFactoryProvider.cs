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

using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// Creates <see cref="IGlyphFactory"/>s. You must <see cref="ExportAttribute"/> this interface with a
	/// <see cref="NameAttribute"/>, a <see cref="ContentTypeAttribute"/> and a <see cref="TagTypeAttribute"/>.
	/// Optional attributes: <see cref="OrderAttribute"/>, <see cref="TextViewRoleAttribute"/>.
	/// </summary>
	public interface IGlyphFactoryProvider {
		/// <summary>
		/// Creates a glyph factory or returns null
		/// </summary>
		/// <param name="view">Text view</param>
		/// <param name="margin">Glyph margin</param>
		/// <returns></returns>
		IGlyphFactory? GetGlyphFactory(IAvaloniaTextView view, IAvaloniaTextViewMargin margin);
	}
}
