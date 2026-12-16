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
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Contracts.Text.Formatting {
	/// <summary>
	/// A line created by an <see cref="IFormattedLineSource"/>
	/// </summary>
	public interface IFormattedLine : IAvaloniaTextViewLine, IDisposable {
		/// <summary>
		/// Updates the snapshots of the line
		/// </summary>
		/// <param name="visualSnapshot">Visual snapshot</param>
		/// <param name="editSnapshot">Edit snapshot</param>
		void SetSnapshot(ITextSnapshot visualSnapshot, ITextSnapshot editSnapshot);

		/// <summary>
		/// Sets the line transform
		/// </summary>
		/// <param name="transform">Line transform</param>
		void SetLineTransform(LineTransform transform);

		/// <summary>
		/// Sets the top of the line
		/// </summary>
		/// <param name="top">Top</param>
		void SetTop(double top);

		/// <summary>
		/// Sets <see cref="ITextViewLine.DeltaY"/>
		/// </summary>
		/// <param name="deltaY">Delta Y</param>
		void SetDeltaY(double deltaY);

		/// <summary>
		/// Sets <see cref="ITextViewLine.Change"/>
		/// </summary>
		/// <param name="change">Change</param>
		void SetChange(TextViewLineChange change);

		/// <summary>
		/// Sets <see cref="IAvaloniaTextViewLine.VisibleArea"/>
		/// </summary>
		/// <param name="visibleArea">Visible area</param>
		void SetVisibleArea(Rect visibleArea);

		/// <summary>
		/// Gets the visual that renders the line, creating it if needed
		/// </summary>
		/// <returns></returns>
		Visual GetOrCreateVisual();

		/// <summary>
		/// Removes the visual created by <see cref="GetOrCreateVisual"/>
		/// </summary>
		void RemoveVisual();
	}
}
