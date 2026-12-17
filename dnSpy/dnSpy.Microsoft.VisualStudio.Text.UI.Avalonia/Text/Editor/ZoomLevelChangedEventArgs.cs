//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

using System;
using Avalonia.Media;

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// Provides information when the zoom level of an <see cref="IAvaloniaTextView"/> changes.
	/// </summary>
	public class ZoomLevelChangedEventArgs : EventArgs {
		/// <summary>
		/// Gets the new zoom level for an <see cref="IAvaloniaTextView"/>.
		/// </summary>
		public double NewZoomLevel { get; }

		/// <summary>
		/// Gets the transform that scales the view to <see cref="NewZoomLevel"/>.
		/// </summary>
		public ITransform ZoomTransform { get; }

		/// <summary>
		/// Initializes a new instance of a <see cref="ZoomLevelChangedEventArgs"/>.
		/// </summary>
		/// <param name="newZoomLevel">The new zoom level for an <see cref="IAvaloniaTextView"/>.</param>
		/// <param name="transform">The transform that scales the view to <paramref name="newZoomLevel"/>.</param>
		public ZoomLevelChangedEventArgs(double newZoomLevel, ITransform transform) {
			NewZoomLevel = newZoomLevel;
			ZoomTransform = transform;
		}
	}
}
