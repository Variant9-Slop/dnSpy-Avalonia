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
using Avalonia.Controls;
using Avalonia.Media;
using dnSpy.Contracts.Text.Formatting;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// A text view shown in an Avalonia control
	/// </summary>
	public interface IAvaloniaTextView : ITextView {
		/// <summary>
		/// Gets the control that shows the text view
		/// </summary>
		Control VisualElement { get; }

		/// <summary>
		/// Gets or sets the background brush
		/// </summary>
		IBrush? Background { get; set; }

		/// <summary>
		/// Gets the formatted lines
		/// </summary>
		new IAvaloniaTextViewLineCollection TextViewLines { get; }

		/// <summary>
		/// Gets the formatted line source
		/// </summary>
		IFormattedLineSource FormattedLineSource { get; }

		/// <summary>
		/// Gets the line transform source
		/// </summary>
		ILineTransformSource LineTransformSource { get; }

		/// <summary>
		/// Gets or sets the zoom level in percent, 100 is the default size
		/// </summary>
		double ZoomLevel { get; set; }

		/// <summary>
		/// Raised when <see cref="Background"/> has changed
		/// </summary>
		event EventHandler<BackgroundBrushChangedEventArgs> BackgroundBrushChanged;

		/// <summary>
		/// Raised when <see cref="ZoomLevel"/> has changed
		/// </summary>
		event EventHandler<ZoomLevelChangedEventArgs> ZoomLevelChanged;

		/// <summary>
		/// Gets an adornment layer
		/// </summary>
		/// <param name="name">Name of the layer, see <see cref="AdornmentLayerDefinition"/></param>
		/// <returns></returns>
		IAdornmentLayer GetAdornmentLayer(string name);

		/// <summary>
		/// Gets a space reservation manager
		/// </summary>
		/// <param name="name">Name of the manager, see <see cref="SpaceReservationManagerDefinition"/></param>
		/// <returns></returns>
		ISpaceReservationManager GetSpaceReservationManager(string name);

		/// <summary>
		/// Gets the formatted line containing a buffer position, formatting it if needed
		/// </summary>
		/// <param name="bufferPosition">Buffer position</param>
		/// <returns></returns>
		new IAvaloniaTextViewLine GetTextViewLineContainingBufferPosition(SnapshotPoint bufferPosition);
	}
}
