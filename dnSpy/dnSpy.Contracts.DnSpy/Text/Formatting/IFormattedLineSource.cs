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
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Contracts.Text.Formatting {
	/// <summary>
	/// Formats the lines of a text view
	/// </summary>
	public interface IFormattedLineSource {
		/// <summary>
		/// Formats a line of the visual buffer. A line is split into several lines if word wrap is enabled.
		/// </summary>
		/// <param name="visualLine">Line in the visual buffer</param>
		/// <returns></returns>
		Collection<IFormattedLine> FormatLineInVisualBuffer(ITextSnapshotLine visualLine);

		/// <summary>
		/// Gets the snapshot of the top buffer
		/// </summary>
		ITextSnapshot TopTextSnapshot { get; }

		/// <summary>
		/// Gets the snapshot of the source buffer
		/// </summary>
		ITextSnapshot SourceTextSnapshot { get; }

		/// <summary>
		/// Gets the text and adornment sequencer
		/// </summary>
		ITextAndAdornmentSequencer TextAndAdornmentSequencer { get; }

		/// <summary>
		/// Gets the tab size
		/// </summary>
		int TabSize { get; }

		/// <summary>
		/// Gets the width of a column
		/// </summary>
		double ColumnWidth { get; }

		/// <summary>
		/// Gets the default line height
		/// </summary>
		double LineHeight { get; }

		/// <summary>
		/// Gets the default height of the text above the baseline
		/// </summary>
		double TextHeightAboveBaseline { get; }

		/// <summary>
		/// Gets the default height of the text below the baseline
		/// </summary>
		double TextHeightBelowBaseline { get; }

		/// <summary>
		/// Gets the indentation of all lines
		/// </summary>
		double BaseIndentation { get; }

		/// <summary>
		/// Gets the word wrap width or 0 if word wrap is disabled
		/// </summary>
		double WordWrapWidth { get; }

		/// <summary>
		/// Gets the maximum indentation of wrapped lines
		/// </summary>
		double MaxAutoIndent { get; }

		/// <summary>
		/// true if display mode text formatting is used
		/// </summary>
		bool UseDisplayMode { get; }

		/// <summary>
		/// Gets the default text run properties
		/// </summary>
		TextRunProperties DefaultTextProperties { get; }
	}
}
