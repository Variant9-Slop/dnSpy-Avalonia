//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

using System;
using Avalonia.Controls;
using Avalonia.Media;
using Microsoft.VisualStudio.Text.Formatting;

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// A text view that renders with Avalonia.
	/// </summary>
	public interface IAvaloniaTextView : ITextView {
		/// <summary>
		/// Gets the <see cref="Control"/> that renders the view.
		/// </summary>
		Control VisualElement { get; }

		/// <summary>
		/// Gets or sets the background for the visual element.
		/// </summary>
		IBrush Background { get; set; }

		/// <summary>
		/// Gets the text view lines as an <see cref="IAvaloniaTextViewLineCollection"/>.
		/// </summary>
		new IAvaloniaTextViewLineCollection TextViewLines { get; }

		/// <summary>
		/// Gets the <see cref="IFormattedLineSource"/> used to format the text in this view.
		/// </summary>
		IFormattedLineSource FormattedLineSource { get; }

		/// <summary>
		/// Gets the <see cref="ILineTransformSource"/> used by this view.
		/// </summary>
		ILineTransformSource LineTransformSource { get; }

		/// <summary>
		/// Gets or sets the Zoom level for the view between 20% to 400%
		/// </summary>
		double ZoomLevel { get; set; }

		/// <summary>
		/// Occurs when the <see cref="Background"/> is set.
		/// </summary>
		event EventHandler<BackgroundBrushChangedEventArgs> BackgroundBrushChanged;

		/// <summary>
		/// Occurs when the <see cref="ZoomLevel"/> is set.
		/// </summary>
		event EventHandler<ZoomLevelChangedEventArgs> ZoomLevelChanged;

		/// <summary>
		/// Gets the adornment layer with the given name.
		/// </summary>
		/// <param name="name">The name of the layer, as given by its exported <see cref="AdornmentLayerDefinition"/>.</param>
		/// <returns>The <see cref="IAdornmentLayer"/>.</returns>
		IAdornmentLayer GetAdornmentLayer(string name);

		/// <summary>
		/// Gets the space reservation manager with the given name.
		/// </summary>
		/// <param name="name">The name of the manager, as given by its exported <see cref="SpaceReservationManagerDefinition"/>.</param>
		/// <returns>The <see cref="ISpaceReservationManager"/>.</returns>
		ISpaceReservationManager GetSpaceReservationManager(string name);

		/// <summary>
		/// Gets the text view line that contains the specified text buffer position.
		/// </summary>
		/// <param name="bufferPosition">
		/// The text buffer position used to search for a text line.
		/// </param>
		/// <returns>
		/// The <see cref="IAvaloniaTextViewLine"/> that contains the specified buffer position.
		/// </returns>
		/// <remarks>
		/// <para>This method returns an <see cref="IAvaloniaTextViewLine"/> if it exists in the view.</para>
		/// <para>If the line does not exist in the cache of formatted lines, it will be formatted and added to the cache.</para>
		/// <para>The returned <see cref="IAvaloniaTextViewLine"/> could be invalidated by either a layout by the view or by subsequent calls to this method.</para>
		/// </remarks>
		/// <exception cref="ArgumentOutOfRangeException"><paramref name="bufferPosition"/> is not a valid buffer position.</exception>
		/// <exception cref="InvalidOperationException"> if the view has not completed initialization.</exception>
		new IAvaloniaTextViewLine GetTextViewLineContainingBufferPosition(SnapshotPoint bufferPosition);
	}
}
