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
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace Microsoft.VisualStudio.Text.Formatting {
	/// <summary>
	/// Paragraph properties of editor lines: left-to-right, left aligned, no indentation, natural line height,
	/// wrapped at the width the line is formatted with
	/// </summary>
	/// <remarks>
	/// Avalonia's text formatter wraps at every wrap opportunity when the paragraph width is 0. To format a line without
	/// wrapping, pass <see cref="double.PositiveInfinity"/> as the width, not 0.
	/// </remarks>
	public class TextFormattingParagraphProperties : TextParagraphProperties {
		readonly TextFormattingRunProperties defaultTextRunProperties;
		readonly double defaultTabSize;

		/// <summary>
		/// Constructor. The tab size is 4 * <see cref="TextFormattingRunProperties.FontRenderingEmSize"/>.
		/// </summary>
		/// <param name="defaultTextRunProperties">Default text run properties</param>
		public TextFormattingParagraphProperties(TextFormattingRunProperties defaultTextRunProperties)
			: this(defaultTextRunProperties, 4 * (defaultTextRunProperties ?? throw new ArgumentNullException(nameof(defaultTextRunProperties))).FontRenderingEmSize) {
		}

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="defaultTextRunProperties">Default text run properties</param>
		/// <param name="defaultTabSize">Width of a tab, or 0 for the text shaper's default width (four spaces)</param>
		public TextFormattingParagraphProperties(TextFormattingRunProperties defaultTextRunProperties, double defaultTabSize) {
			if (defaultTabSize < 0 || double.IsNaN(defaultTabSize) || double.IsInfinity(defaultTabSize))
				throw new ArgumentOutOfRangeException(nameof(defaultTabSize));
			this.defaultTextRunProperties = defaultTextRunProperties ?? throw new ArgumentNullException(nameof(defaultTextRunProperties));
			this.defaultTabSize = defaultTabSize;
		}

		/// <summary>
		/// Gets the width of a tab, or 0 for the text shaper's default width
		/// </summary>
		public override double DefaultIncrementalTab => defaultTabSize;

		/// <summary>
		/// Gets the default text run properties
		/// </summary>
		public override TextRunProperties DefaultTextRunProperties => defaultTextRunProperties;

		/// <summary>
		/// Returns true: each formatted line starts a paragraph. With no <see cref="Indent"/> it doesn't change the layout.
		/// </summary>
		public override bool FirstLineInParagraph => true;

		/// <summary>
		/// Returns <see cref="FlowDirection.LeftToRight"/>
		/// </summary>
		public override FlowDirection FlowDirection => FlowDirection.LeftToRight;

		/// <summary>
		/// Returns <see cref="TextAlignment.Left"/>
		/// </summary>
		public override TextAlignment TextAlignment => TextAlignment.Left;

		/// <summary>
		/// Returns 0, no indentation
		/// </summary>
		public override double Indent => 0;

		/// <summary>
		/// Returns 0: the line height is the natural height of its text
		/// </summary>
		public sealed override double LineHeight => 0;

		/// <summary>
		/// Returns <see cref="TextWrapping.Wrap"/>: text wraps at the width the line is formatted with; it doesn't wrap
		/// with a width of <see cref="double.PositiveInfinity"/>
		/// </summary>
		public sealed override TextWrapping TextWrapping => TextWrapping.Wrap;
	}
}
