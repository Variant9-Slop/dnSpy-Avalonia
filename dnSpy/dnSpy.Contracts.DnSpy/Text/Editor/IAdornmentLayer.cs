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
using System.Collections.ObjectModel;
using Avalonia.Controls;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// An adornment layer of an <see cref="IAvaloniaTextView"/>
	/// </summary>
	public interface IAdornmentLayer {
		/// <summary>
		/// Gets the text view
		/// </summary>
		IAvaloniaTextView TextView { get; }

		/// <summary>
		/// true if there are no adornments
		/// </summary>
		bool IsEmpty { get; }

		/// <summary>
		/// Gets or sets the opacity of the layer
		/// </summary>
		double Opacity { get; set; }

		/// <summary>
		/// Gets all adornments
		/// </summary>
		ReadOnlyCollection<IAdornmentLayerElement> Elements { get; }

		/// <summary>
		/// Adds an adornment. Returns false if it wasn't added because <paramref name="visualSpan"/> isn't
		/// in the formatted lines.
		/// </summary>
		/// <param name="behavior">Positioning behavior</param>
		/// <param name="visualSpan">Span the adornment is associated with or null. It's removed when this span is reformatted.</param>
		/// <param name="tag">Tag or null</param>
		/// <param name="adornment">Adornment</param>
		/// <param name="removedCallback">Called when the adornment is removed or null</param>
		/// <returns></returns>
		bool AddAdornment(AdornmentPositioningBehavior behavior, SnapshotSpan? visualSpan, object? tag, Control adornment, AdornmentRemovedCallback? removedCallback);

		/// <summary>
		/// Adds a <see cref="AdornmentPositioningBehavior.TextRelative"/> adornment. Returns false if it wasn't
		/// added because <paramref name="visualSpan"/> isn't in the formatted lines.
		/// </summary>
		/// <param name="visualSpan">Span the adornment is associated with. It's removed when this span is reformatted.</param>
		/// <param name="tag">Tag or null</param>
		/// <param name="adornment">Adornment</param>
		/// <returns></returns>
		bool AddAdornment(SnapshotSpan visualSpan, object? tag, Control adornment);

		/// <summary>
		/// Removes an adornment
		/// </summary>
		/// <param name="adornment">Adornment</param>
		void RemoveAdornment(Control adornment);

		/// <summary>
		/// Removes all adornments with a tag
		/// </summary>
		/// <param name="tag">Tag</param>
		void RemoveAdornmentsByTag(object tag);

		/// <summary>
		/// Removes all adornments whose span intersects a span
		/// </summary>
		/// <param name="visualSpan">Span</param>
		void RemoveAdornmentsByVisualSpan(SnapshotSpan visualSpan);

		/// <summary>
		/// Removes all matching adornments
		/// </summary>
		/// <param name="match">Returns true if the adornment should be removed</param>
		void RemoveMatchingAdornments(Predicate<IAdornmentLayerElement> match);

		/// <summary>
		/// Removes all matching adornments whose span intersects a span
		/// </summary>
		/// <param name="visualSpan">Span</param>
		/// <param name="match">Returns true if the adornment should be removed</param>
		void RemoveMatchingAdornments(SnapshotSpan visualSpan, Predicate<IAdornmentLayerElement> match);

		/// <summary>
		/// Removes all adornments
		/// </summary>
		void RemoveAllAdornments();
	}
}
