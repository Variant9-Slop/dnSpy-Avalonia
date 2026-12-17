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
using Avalonia.Media;
using Microsoft.VisualStudio.Text.Formatting;

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// The lines of an <see cref="IAvaloniaTextView"/>
	/// </summary>
	public interface IAvaloniaTextViewLineCollection : ITextViewLineCollection {
		/// <summary>
		/// Gets the geometry of the text of <paramref name="bufferSpan"/>: one rectangle per line, from the start to the end of the span's text on that line
		/// </summary>
		/// <param name="bufferSpan">Span in the view's edit buffer</param>
		/// <returns>The geometry, or null if no part of the span is in a formatted line</returns>
		Geometry GetTextMarkerGeometry(SnapshotSpan bufferSpan);

		/// <summary>
		/// Gets the geometry of the text of <paramref name="bufferSpan"/>: one rectangle per line, from the start to the end of the span's text on that line
		/// </summary>
		/// <param name="bufferSpan">Span in the view's edit buffer</param>
		/// <param name="clipToViewport">true to clip the geometry to the viewport</param>
		/// <param name="padding">Padding added around each rectangle</param>
		/// <returns>The geometry, or null if no part of the span is in a formatted line</returns>
		Geometry GetTextMarkerGeometry(SnapshotSpan bufferSpan, bool clipToViewport, Thickness padding);

		/// <summary>
		/// Gets the geometry of the lines of <paramref name="bufferSpan"/>: one rectangle per line, over the full width of the view
		/// </summary>
		/// <param name="bufferSpan">Span in the view's edit buffer</param>
		/// <returns>The geometry, or null if no part of the span is in a formatted line</returns>
		Geometry GetLineMarkerGeometry(SnapshotSpan bufferSpan);

		/// <summary>
		/// Gets the geometry of the lines of <paramref name="bufferSpan"/>: one rectangle per line, over the full width of the view
		/// </summary>
		/// <param name="bufferSpan">Span in the view's edit buffer</param>
		/// <param name="clipToViewport">true to clip the geometry to the viewport</param>
		/// <param name="padding">Padding added around each rectangle</param>
		/// <returns>The geometry, or null if no part of the span is in a formatted line</returns>
		Geometry GetLineMarkerGeometry(SnapshotSpan bufferSpan, bool clipToViewport, Thickness padding);

		/// <summary>
		/// Gets the text marker geometry of <paramref name="bufferSpan"/> if it's on one line, else its line marker geometry
		/// </summary>
		/// <param name="bufferSpan">Span in the view's edit buffer</param>
		/// <param name="clipToViewport">true to clip the geometry to the viewport</param>
		/// <param name="padding">Padding added around each rectangle</param>
		/// <returns>The geometry, or null if no part of the span is in a formatted line</returns>
		Geometry GetMarkerGeometry(SnapshotSpan bufferSpan, bool clipToViewport, Thickness padding);

		/// <summary>
		/// Gets the text marker geometry of <paramref name="bufferSpan"/> if it's on one line, else its line marker geometry
		/// </summary>
		/// <param name="bufferSpan">Span in the view's edit buffer</param>
		/// <returns>The geometry, or null if no part of the span is in a formatted line</returns>
		Geometry GetMarkerGeometry(SnapshotSpan bufferSpan);

		/// <summary>
		/// Gets the formatted line containing <paramref name="bufferPosition"/>
		/// </summary>
		/// <param name="bufferPosition">Position in the view's edit buffer</param>
		/// <returns>The line, or null if the position isn't in a formatted line</returns>
		new IAvaloniaTextViewLine GetTextViewLineContainingBufferPosition(SnapshotPoint bufferPosition);

		/// <summary>
		/// Gets all formatted lines
		/// </summary>
		ReadOnlyCollection<IAvaloniaTextViewLine> AvaloniaTextViewLines { get; }

		/// <summary>
		/// Gets a formatted line
		/// </summary>
		/// <param name="index">Index of the line</param>
		/// <returns></returns>
		new IAvaloniaTextViewLine this[int index] { get; }

		/// <summary>
		/// Gets the first line that is at least partially visible
		/// </summary>
		new IAvaloniaTextViewLine FirstVisibleLine { get; }

		/// <summary>
		/// Gets the last line that is at least partially visible
		/// </summary>
		new IAvaloniaTextViewLine LastVisibleLine { get; }
	}
}
