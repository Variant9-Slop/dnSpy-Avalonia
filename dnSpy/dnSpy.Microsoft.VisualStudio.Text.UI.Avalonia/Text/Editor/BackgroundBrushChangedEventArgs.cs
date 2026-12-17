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

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// Provides information when the background of an <see cref="IAvaloniaTextView"/> changes.
	/// </summary>
	public class BackgroundBrushChangedEventArgs : EventArgs {
		/// <summary>
		/// Gets the new background brush. It is null if the view has no background.
		/// </summary>
		public IBrush NewBackgroundBrush { get; }

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="newBackgroundBrush">The new background brush, or null if the view has no background</param>
		public BackgroundBrushChangedEventArgs(IBrush newBackgroundBrush) => NewBackgroundBrush = newBackgroundBrush;
	}
}
