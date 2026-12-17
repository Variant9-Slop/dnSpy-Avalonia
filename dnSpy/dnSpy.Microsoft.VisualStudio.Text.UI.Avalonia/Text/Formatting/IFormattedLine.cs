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
using Avalonia;

namespace Microsoft.VisualStudio.Text.Formatting {
	/// <summary>
	/// A formatted line created by an <see cref="IFormattedLineSource"/>. The text view positions it and creates its visual.
	/// </summary>
	public interface IFormattedLine : IAvaloniaTextViewLine, IDisposable {
		/// <summary>
		/// Updates the line to new snapshots of the visual and edit buffers. The snapshots must not change the text
		/// of this line.
		/// </summary>
		/// <param name="visualSnapshot">New snapshot of the visual buffer</param>
		/// <param name="editSnapshot">New snapshot of the edit buffer</param>
		void SetSnapshot(ITextSnapshot visualSnapshot, ITextSnapshot editSnapshot);

		/// <summary>
		/// Sets the line transform
		/// </summary>
		/// <param name="transform">New line transform</param>
		void SetLineTransform(LineTransform transform);

		/// <summary>
		/// Sets <see cref="ITextViewLine.Top"/>
		/// </summary>
		/// <param name="top">New top of the line, in the view's coordinates</param>
		void SetTop(double top);

		/// <summary>
		/// Sets <see cref="ITextViewLine.DeltaY"/>
		/// </summary>
		/// <param name="deltaY">Distance the line moved since the previous layout</param>
		void SetDeltaY(double deltaY);

		/// <summary>
		/// Sets <see cref="ITextViewLine.Change"/>
		/// </summary>
		/// <param name="change">How the line changed since the previous layout</param>
		void SetChange(TextViewLineChange change);

		/// <summary>
		/// Sets <see cref="IAvaloniaTextViewLine.VisibleArea"/>
		/// </summary>
		/// <param name="visibleArea">Visible area of the view, in the view's coordinates</param>
		void SetVisibleArea(Rect visibleArea);

		/// <summary>
		/// Gets the visual that draws this line, creating it the first time
		/// </summary>
		/// <returns></returns>
		Visual GetOrCreateVisual();

		/// <summary>
		/// Releases the visual created by <see cref="GetOrCreateVisual"/> (if any)
		/// </summary>
		void RemoveVisual();
	}
}
