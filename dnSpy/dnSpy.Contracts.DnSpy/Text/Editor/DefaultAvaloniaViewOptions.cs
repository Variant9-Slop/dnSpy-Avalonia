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

using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// <see cref="IAvaloniaTextView"/> options
	/// </summary>
	public static class DefaultAvaloniaViewOptions {
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
		public const string EnableHighlightCurrentLineName = "Adornments/HighlightCurrentLine/Enable";
		public static readonly EditorOptionKey<bool> EnableHighlightCurrentLineId = new EditorOptionKey<bool>(EnableHighlightCurrentLineName);
		public const string EnableSimpleGraphicsName = "Graphics/Simple/Enable";
		public static readonly EditorOptionKey<bool> EnableSimpleGraphicsId = new EditorOptionKey<bool>(EnableSimpleGraphicsName);
		public const string UseReducedOpacityForHighContrastOptionName = "UseReducedOpacityForHighContrast";
		public static readonly EditorOptionKey<bool> UseReducedOpacityForHighContrastOptionId = new EditorOptionKey<bool>(UseReducedOpacityForHighContrastOptionName);
		public const string EnableMouseWheelZoomName = "TextView/MouseWheelZoom";
		public static readonly EditorOptionKey<bool> EnableMouseWheelZoomId = new EditorOptionKey<bool>(EnableMouseWheelZoomName);
		public const string AppearanceCategoryName = "Appearance/Category";
		public static readonly EditorOptionKey<string> AppearanceCategory = new EditorOptionKey<string>(AppearanceCategoryName);
		public const string ZoomLevelName = "TextView/ZoomLevel";
		public static readonly EditorOptionKey<double> ZoomLevelId = new EditorOptionKey<double>(ZoomLevelName);
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
	}
}
