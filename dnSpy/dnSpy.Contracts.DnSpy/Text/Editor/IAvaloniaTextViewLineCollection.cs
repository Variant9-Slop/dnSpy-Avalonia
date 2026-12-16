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
using dnSpy.Contracts.Text.Formatting;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// The formatted lines of an <see cref="IAvaloniaTextView"/>
	/// </summary>
	public interface IAvaloniaTextViewLineCollection : ITextViewLineCollection {
		/// <summary>
		/// Gets a line
		/// </summary>
		/// <param name="index">Index</param>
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

		/// <summary>
		/// Gets all lines
		/// </summary>
		ReadOnlyCollection<IAvaloniaTextViewLine> AvaloniaTextViewLines { get; }

		/// <summary>
		/// Gets the line containing a buffer position or null if it's not in this collection
		/// </summary>
		/// <param name="bufferPosition">Buffer position</param>
		/// <returns></returns>
		new IAvaloniaTextViewLine? GetTextViewLineContainingBufferPosition(SnapshotPoint bufferPosition);

		/// <summary>
		/// Gets the geometry of the text of a span or null if no part of it is in this collection
		/// </summary>
		/// <param name="bufferSpan">Span</param>
		/// <returns></returns>
		Geometry? GetTextMarkerGeometry(SnapshotSpan bufferSpan);

		/// <summary>
		/// Gets the geometry of the text of a span or null if no part of it is in this collection
		/// </summary>
		/// <param name="bufferSpan">Span</param>
		/// <param name="clipToViewport">true to clip the geometry to the viewport</param>
		/// <param name="padding">Padding added to each line's bounds</param>
		/// <returns></returns>
		Geometry? GetTextMarkerGeometry(SnapshotSpan bufferSpan, bool clipToViewport, Thickness padding);

		/// <summary>
		/// Gets the geometry of the lines of a span or null if no part of it is in this collection
		/// </summary>
		/// <param name="bufferSpan">Span</param>
		/// <returns></returns>
		Geometry? GetLineMarkerGeometry(SnapshotSpan bufferSpan);

		/// <summary>
		/// Gets the geometry of the lines of a span or null if no part of it is in this collection
		/// </summary>
		/// <param name="bufferSpan">Span</param>
		/// <param name="clipToViewport">true to clip the geometry to the viewport</param>
		/// <param name="padding">Padding added to each line's bounds</param>
		/// <returns></returns>
		Geometry? GetLineMarkerGeometry(SnapshotSpan bufferSpan, bool clipToViewport, Thickness padding);

		/// <summary>
		/// Gets the geometry of a span (text geometry if it's within one line, else line geometry) or null
		/// if no part of it is in this collection
		/// </summary>
		/// <param name="bufferSpan">Span</param>
		/// <returns></returns>
		Geometry? GetMarkerGeometry(SnapshotSpan bufferSpan);

		/// <summary>
		/// Gets the geometry of a span (text geometry if it's within one line, else line geometry) or null
		/// if no part of it is in this collection
		/// </summary>
		/// <param name="bufferSpan">Span</param>
		/// <param name="clipToViewport">true to clip the geometry to the viewport</param>
		/// <param name="padding">Padding added to each line's bounds</param>
		/// <returns></returns>
		Geometry? GetMarkerGeometry(SnapshotSpan bufferSpan, bool clipToViewport, Thickness padding);
	}
}
