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

using Avalonia.Controls;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// An adornment in an <see cref="IAdornmentLayer"/>
	/// </summary>
	public interface IAdornmentLayerElement {
		/// <summary>
		/// Gets the span the adornment is associated with or null
		/// </summary>
		SnapshotSpan? VisualSpan { get; }

		/// <summary>
		/// Gets the positioning behavior
		/// </summary>
		AdornmentPositioningBehavior Behavior { get; }

		/// <summary>
		/// Gets the adornment
		/// </summary>
		Control Adornment { get; }

		/// <summary>
		/// Gets the tag or null
		/// </summary>
		object? Tag { get; }

		/// <summary>
		/// Gets the callback that is called when the adornment is removed or null
		/// </summary>
		AdornmentRemovedCallback? RemovedCallback { get; }
	}
}
