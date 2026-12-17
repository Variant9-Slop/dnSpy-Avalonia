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
using Avalonia.Media.TextFormatting;

namespace Microsoft.VisualStudio.Text.Formatting {
	/// <summary>
	/// Formats the lines of a text view's visual buffer
	/// </summary>
	public interface IFormattedLineSource {
		/// <summary>
		/// Formats a line of the visual buffer
		/// </summary>
		/// <param name="visualLine">Line in <see cref="TopTextSnapshot"/></param>
		/// <returns>The formatted lines of the line, more than one if it's word wrapped</returns>
		Collection<IFormattedLine> FormatLineInVisualBuffer(ITextSnapshotLine visualLine);

		/// <summary>
		/// Gets the snapshot of the visual buffer (the top buffer of the view's buffer graph) that is formatted
		/// </summary>
		ITextSnapshot TopTextSnapshot { get; }

		/// <summary>
		/// Gets the snapshot of the source buffer whose text is formatted
		/// </summary>
		ITextSnapshot SourceTextSnapshot { get; }

		/// <summary>
		/// Gets the sequencer that interleaves the text with intra-text adornments
		/// </summary>
		ITextAndAdornmentSequencer TextAndAdornmentSequencer { get; }

		/// <summary>
		/// Gets the tab size, in columns
		/// </summary>
		int TabSize { get; }

		/// <summary>
		/// Gets the width of a column, the width of a space character in the default font
		/// </summary>
		double ColumnWidth { get; }

		/// <summary>
		/// Gets the height of a line formatted with the default text properties
		/// </summary>
		double LineHeight { get; }

		/// <summary>
		/// Gets the height of the default text above the baseline
		/// </summary>
		double TextHeightAboveBaseline { get; }

		/// <summary>
		/// Gets the height of the default text below the baseline
		/// </summary>
		double TextHeightBelowBaseline { get; }

		/// <summary>
		/// Gets the indentation added to every line
		/// </summary>
		double BaseIndentation { get; }

		/// <summary>
		/// Gets the width at which lines are word wrapped, or 0 if they aren't wrapped
		/// </summary>
		double WordWrapWidth { get; }

		/// <summary>
		/// Gets the maximum indentation of a word wrapped line's continuation lines
		/// </summary>
		double MaxAutoIndent { get; }

		/// <summary>
		/// true if text is formatted for display (pixel aligned), false for ideal (resolution independent) layout
		/// </summary>
		bool UseDisplayMode { get; }

		/// <summary>
		/// Gets the default text properties
		/// </summary>
		TextRunProperties DefaultTextProperties { get; }
	}
}
