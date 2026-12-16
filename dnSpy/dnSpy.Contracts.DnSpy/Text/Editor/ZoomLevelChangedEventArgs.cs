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

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// <see cref="IAvaloniaTextView.ZoomLevelChanged"/> event args
	/// </summary>
	public class ZoomLevelChangedEventArgs : EventArgs {
		/// <summary>
		/// Gets the new zoom level in percent
		/// </summary>
		public double NewZoomLevel { get; }

		/// <summary>
		/// Gets the transform that scales the text view to the new zoom level
		/// </summary>
		public ITransform ZoomTransform { get; }

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="newZoomLevel">New zoom level in percent</param>
		/// <param name="transform">Transform that scales the text view to the new zoom level</param>
		public ZoomLevelChangedEventArgs(double newZoomLevel, ITransform transform) {
			NewZoomLevel = newZoomLevel;
			ZoomTransform = transform;
		}
	}
}
