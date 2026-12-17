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

using Avalonia.Media.TextFormatting;

namespace Microsoft.VisualStudio.Text.Formatting {
	/// <summary>
	/// Creates the paragraph properties of formatted lines. This is a MEF component part, export it with a
	/// ContentTypeAttribute; the formatted line source of a view picks the export matching the content type.
	/// </summary>
	public interface ITextParagraphPropertiesFactoryService {
		/// <summary>
		/// Creates the paragraph properties of a line, or returns null to use the default ones
		/// </summary>
		/// <param name="formattedLineSource">Formatted line source that formats the line</param>
		/// <param name="textProperties">Default text properties</param>
		/// <param name="line">Span of the line</param>
		/// <param name="lineStart">Start of the line</param>
		/// <param name="lineSegment">Index of the formatted line in a word wrapped line, 0 for the first one</param>
		/// <returns></returns>
		TextParagraphProperties Create(IFormattedLineSource formattedLineSource, TextFormattingRunProperties textProperties, IMappingSpan line, IMappingPoint lineStart, int lineSegment);
	}
}
