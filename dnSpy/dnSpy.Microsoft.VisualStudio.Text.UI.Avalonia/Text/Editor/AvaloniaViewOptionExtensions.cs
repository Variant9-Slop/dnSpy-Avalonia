//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

using System;

namespace Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods {
	/// <summary>
	/// Provides methods to get the <see cref="DefaultAvaloniaViewOptions"/> values.
	/// </summary>
	public static class AvaloniaViewOptionExtensions {
		#region Extension methods

		/// <summary>
		/// Determines whether the option to highlight the current line is enabled.
		/// </summary>
		/// <param name="options">The <see cref="IEditorOptions"/>.</param>
		/// <returns><c>true</c> if the highlight option was enabled, otherwise <c>false</c>.</returns>
		public static bool IsHighlightCurrentLineEnabled(this IEditorOptions options) {
			if (options == null)
				throw new ArgumentNullException(nameof(options));

			return options.GetOptionValue<bool>(DefaultAvaloniaViewOptions.EnableHighlightCurrentLineId);
		}

		/// <summary>
		/// Determines whether the option to draw a gradient selection is enabled.
		/// </summary>
		/// <param name="options">The <see cref="IEditorOptions"/>.</param>
		/// <returns><c>true</c> if the draw selection gradient option was enabled, otherwise <c>false</c>.</returns>
		public static bool IsSimpleGraphicsEnabled(this IEditorOptions options) {
			if (options == null)
				throw new ArgumentNullException(nameof(options));

			return options.GetOptionValue<bool>(DefaultAvaloniaViewOptions.EnableSimpleGraphicsId);
		}

		/// <summary>
		///  Determines whether to allow mouse wheel zooming
		/// </summary>
		/// <param name="options">The set of editor options.</param>
		/// <returns><c>true</c> if the mouse wheel zooming is enabled, otherwise <c>false</c>.</returns>
		/// <remarks>Disabling the mouse wheel zooming does NOT turn off Zooming (it disables zooming using mouse wheel)</remarks>
		public static bool IsMouseWheelZoomEnabled(this IEditorOptions options) {
			if (options == null)
				throw new ArgumentNullException(nameof(options));

			return options.GetOptionValue<bool>(DefaultAvaloniaViewOptions.EnableMouseWheelZoomId);
		}

		/// <summary>
		/// Specifies the appearance category.
		/// </summary>
		/// <param name="options">The <see cref="IEditorOptions"/>.</param>
		/// <returns>The appearance category, which determines where to look up font properties and colors.</returns>
		public static string AppearanceCategory(this IEditorOptions options) {
			if (options == null)
				throw new ArgumentNullException(nameof(options));

			return options.GetOptionValue<string>(DefaultAvaloniaViewOptions.AppearanceCategory);
		}

		/// <summary>
		/// Specifies the persisted zoomlevel.
		/// </summary>
		/// <param name="options">The <see cref="IEditorOptions"/>.</param>
		/// <returns>The zoomlevel, which scales the view up or down.</returns>
		public static double ZoomLevel(this IEditorOptions options) {
			if (options == null)
				throw new ArgumentNullException(nameof(options));

			return options.GetOptionValue<double>(DefaultAvaloniaViewOptions.ZoomLevelId);
		}

		#endregion
	}
}
