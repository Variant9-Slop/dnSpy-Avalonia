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
using System.Diagnostics;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using dnSpy.Contracts.DnSpy.Text.WPF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Formatting {
	sealed class LinePartsTextSource : ITextSource {
		readonly LinePartsCollection linePartsCollection;
		public int Length => linePartsCollection.Length;
		readonly string text;
		int endColumn;
		int linePartIndex;
		int totalBadChars;

		public LinePartsTextSource(LinePartsCollection linePartsCollection) {
			this.linePartsCollection = linePartsCollection ?? throw new ArgumentNullException(nameof(linePartsCollection));
			text = linePartsCollection.Span.GetText();
		}

		public TextRun GetTextRun(int textSourceCharacterIndex) {
			var linePart = linePartsCollection.GetLinePartFromColumn(textSourceCharacterIndex, ref linePartIndex);
			if (linePart is null || textSourceCharacterIndex >= endColumn)
				return endOfLine;
			var part = linePart.Value;
			if (part.AdornmentElement is not null)
				return new AdornmentTextRun(part);
			else {
				int offs = textSourceCharacterIndex - part.Column;
				int baseOffset = part.Span.Start + offs;
				int length = part.ColumnLength - offs;
				Debug.Assert(length >= 0);
				if (length > endColumn - textSourceCharacterIndex)
					length = endColumn - textSourceCharacterIndex;
				var text = this.text;
				for (int i = 0; i < length; i++) {
					uint cp = text[baseOffset + i];
					if (char.IsHighSurrogate((char)cp) && i + 1 < length) {
						uint lo = text[baseOffset + i + 1];
						if (char.IsLowSurrogate((char)lo)) {
							cp = 0x10000 + ((cp - 0xD800) << 10) + (lo - 0xDC00);
							i++;
						}
					}
					if (WpfUnicodeUtils.IsBadWpfFormatterChar(cp)) {
						totalBadChars++;
						Debug.Assert(totalBadChars <= WpfUnicodeUtils.MAX_BAD_CHARS);
						if (totalBadChars == WpfUnicodeUtils.MAX_BAD_CHARS) {
							endColumn = textSourceCharacterIndex + i;
							length = i;
							break;
						}
					}
				}
				if (length == 0)
					return endOfLine;
				return new TextCharacters(text.AsMemory(baseOffset, length), part.TextRunProperties!);
			}
		}
		static readonly TextEndOfLine endOfLine = new TextEndOfLine(1);
		public TextEndOfLine EndOfLine => endOfLine;

		sealed class AdornmentTextRun : DrawableTextRun {
			public override int Length { get; }
			public override TextRunProperties? Properties { get; }
			public override Size Size => new Size(adornmentElement.Width, adornmentElement.TextHeight);
			public override double Baseline => adornmentElement.Baseline;
			readonly IAdornmentElement adornmentElement;

			public AdornmentTextRun(in LinePart linePart) {
				Debug2.Assert(linePart.AdornmentElement is not null);
				adornmentElement = linePart.AdornmentElement;
				Length = linePart.ColumnLength;
				Properties = linePart.TextRunProperties;
			}

			public override void Draw(DrawingContext drawingContext, Point origin) {
				// IntraTextAdornment service does this in its own adornment layer
			}
		}

		public SnapshotPoint ConvertColumnToBufferPosition(int column) => linePartsCollection.ConvertColumnToBufferPosition(column);

		/// <summary>
		/// Gets the character at a column, or 0 if it's in an adornment or past the end of the text
		/// </summary>
		/// <param name="column">Column</param>
		/// <param name="linePartsIndex">Index of the line part to search first, updated by this method</param>
		/// <returns></returns>
		public char GetCharacter(int column, ref int linePartsIndex) {
			var linePart = linePartsCollection.GetLinePartFromColumn(column, ref linePartsIndex);
			if (linePart is null || linePart.Value.AdornmentElement is not null)
				return '\0';
			return text[linePart.Value.Span.Start + column - linePart.Value.Column];
		}

		public int GetColumnOfFirstNonWhitespace() {
			int column = 0;
			foreach (var part in linePartsCollection.LineParts) {
				if (part.AdornmentElement is not null)
					break;
				int len = part.Span.Length;
				int start = part.Span.Start;
				for (int i = 0; i < len; i++, start++) {
					if (!char.IsWhiteSpace(text[start]))
						return column + i;
				}
				column += part.ColumnLength;
			}
			return column;
		}

		public void SetEndColumn(int endColumn) {
			this.endColumn = endColumn;
			totalBadChars = 0;
		}
	}
}
