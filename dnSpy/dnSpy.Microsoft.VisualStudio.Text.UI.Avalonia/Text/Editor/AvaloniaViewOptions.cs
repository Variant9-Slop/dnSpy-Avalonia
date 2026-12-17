//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Utilities;

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// Represents common <see cref="IAvaloniaTextView"/> options.
	/// </summary>
	public static class DefaultAvaloniaViewOptions {
		/// <summary>
		/// Determines whether to enable the highlight current line adornment.
		/// </summary>
		public static readonly EditorOptionKey<bool> EnableHighlightCurrentLineId = new EditorOptionKey<bool>(EnableHighlightCurrentLineName);
		/// <summary>
		/// The name of <see cref="EnableHighlightCurrentLineId"/>.
		/// </summary>
		public const string EnableHighlightCurrentLineName = "Adornments/HighlightCurrentLine/Enable";

		/// <summary>
		/// Determines whether to draw simple graphics (a solid color selection instead of a gradient).
		/// </summary>
		public static readonly EditorOptionKey<bool> EnableSimpleGraphicsId = new EditorOptionKey<bool>(EnableSimpleGraphicsName);
		/// <summary>
		/// The name of <see cref="EnableSimpleGraphicsId"/>.
		/// </summary>
		public const string EnableSimpleGraphicsName = "Graphics/Simple/Enable";

		/// <summary>
		/// Determines whether the opacity of text markers and selection is reduced in high contrast mode.
		/// </summary>
		public static readonly EditorOptionKey<bool> UseReducedOpacityForHighContrastOptionId = new EditorOptionKey<bool>(UseReducedOpacityForHighContrastOptionName);
		/// <summary>
		/// The name of <see cref="UseReducedOpacityForHighContrastOptionId"/>.
		/// </summary>
		public const string UseReducedOpacityForHighContrastOptionName = "UseReducedOpacityForHighContrast";

		/// <summary>
		/// Determines whether to enable mouse wheel zooming
		/// </summary>
		public static readonly EditorOptionKey<bool> EnableMouseWheelZoomId = new EditorOptionKey<bool>(EnableMouseWheelZoomName);
		/// <summary>
		/// The name of <see cref="EnableMouseWheelZoomId"/>.
		/// </summary>
		public const string EnableMouseWheelZoomName = "TextView/MouseWheelZoom";

		/// <summary>
		/// Determines the appearance category of a view, which selects a ClassificationFormatMap and EditorFormatMap.
		/// </summary>
		public static readonly EditorOptionKey<string> AppearanceCategory = new EditorOptionKey<string>(AppearanceCategoryName);
		/// <summary>
		/// The name of <see cref="AppearanceCategory"/>.
		/// </summary>
		public const string AppearanceCategoryName = "Appearance/Category";

		/// <summary>
		/// Determines the view zoom level.
		/// </summary>
		public static readonly EditorOptionKey<double> ZoomLevelId = new EditorOptionKey<double>(ZoomLevelName);
		/// <summary>
		/// The name of <see cref="ZoomLevelId"/>.
		/// </summary>
		public const string ZoomLevelName = "TextView/ZoomLevel";
	}

	/// <summary>
	/// Represents the option to highlight the current line.
	/// </summary>
	[Export(typeof(EditorOptionDefinition))]
	[Name(DefaultAvaloniaViewOptions.EnableHighlightCurrentLineName)]
	public sealed class HighlightCurrentLineOption : AvaloniaViewOptionDefinition<bool> {
		/// <summary>
		/// Gets the default value.
		/// </summary>
		public override bool Default { get { return true; } }

		/// <summary>
		/// Gets the key for the highlight current line option.
		/// </summary>
		public override EditorOptionKey<bool> Key { get { return DefaultAvaloniaViewOptions.EnableHighlightCurrentLineId; } }
	}

	/// <summary>
	/// Represents the option to draw a selection gradient as opposed to a solid color selection.
	/// </summary>
	[Export(typeof(EditorOptionDefinition))]
	[Name(DefaultAvaloniaViewOptions.EnableSimpleGraphicsName)]
	public sealed class SimpleGraphicsOption : AvaloniaViewOptionDefinition<bool> {
		/// <summary>
		/// Gets the default value.
		/// </summary>
		public override bool Default { get { return false; } }

		/// <summary>
		/// Gets the key for the simple graphics option.
		/// </summary>
		public override EditorOptionKey<bool> Key { get { return DefaultAvaloniaViewOptions.EnableSimpleGraphicsId; } }
	}

	/// <summary>
	/// Represents the option to reduce the opacity of text markers and selection in high contrast mode.
	/// </summary>
	[Export(typeof(EditorOptionDefinition))]
	[Name(DefaultAvaloniaViewOptions.UseReducedOpacityForHighContrastOptionName)]
	public sealed class UseReducedOpacityForHighContrastOption : EditorOptionDefinition<bool> {
		/// <summary>
		/// Gets the default value.
		/// </summary>
		public override bool Default { get { return false; } }

		/// <summary>
		/// Gets the key for the use reduced opacity option.
		/// </summary>
		public override EditorOptionKey<bool> Key { get { return DefaultAvaloniaViewOptions.UseReducedOpacityForHighContrastOptionId; } }
	}

	/// <summary>
	/// Defines the option to enable the mouse wheel zoom
	/// </summary>
	[Export(typeof(EditorOptionDefinition))]
	[Name(DefaultAvaloniaViewOptions.EnableMouseWheelZoomName)]
	public sealed class MouseWheelZoomEnabled : AvaloniaViewOptionDefinition<bool> {
		/// <summary>
		/// Gets the default value, which is <c>true</c>.
		/// </summary>
		public override bool Default { get { return true; } }

		/// <summary>
		/// Gets the key for the mouse wheel zoom option.
		/// </summary>
		public override EditorOptionKey<bool> Key { get { return DefaultAvaloniaViewOptions.EnableMouseWheelZoomId; } }
	}

	/// <summary>
	/// Defines the appearance category.
	/// </summary>
	[Export(typeof(EditorOptionDefinition))]
	[Name(DefaultAvaloniaViewOptions.AppearanceCategoryName)]
	public sealed class AppearanceCategoryOption : AvaloniaViewOptionDefinition<string> {
		/// <summary>
		/// Gets the default value.
		/// </summary>
		public override string Default { get { return "text"; } }

		/// <summary>
		/// Gets the key for the appearance category option.
		/// </summary>
		public override EditorOptionKey<string> Key { get { return DefaultAvaloniaViewOptions.AppearanceCategory; } }
	}

	/// <summary>
	/// Defines the zoomlevel.
	/// </summary>
	[Export(typeof(EditorOptionDefinition))]
	[Name(DefaultAvaloniaViewOptions.ZoomLevelName)]
	public sealed class ZoomLevel : AvaloniaViewOptionDefinition<double> {
		/// <summary>
		/// Gets the default value.
		/// </summary>
		public override double Default { get { return (int)ZoomConstants.DefaultZoom; } }

		/// <summary>
		/// Gets the key for the text view zoom level.
		/// </summary>
		public override EditorOptionKey<double> Key { get { return DefaultAvaloniaViewOptions.ZoomLevelId; } }
	}
}
