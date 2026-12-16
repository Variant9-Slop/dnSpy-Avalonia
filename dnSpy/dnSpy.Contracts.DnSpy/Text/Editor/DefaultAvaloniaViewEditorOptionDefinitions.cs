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

using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Contracts.Text.Editor {
	[Export(typeof(EditorOptionDefinition))]
	[Name(DefaultAvaloniaViewOptions.EnableHighlightCurrentLineName)]
	sealed class EnableHighlightCurrentLineEditorOptionDefinition : AvaloniaViewOptionDefinition<bool> {
		public override bool Default => false;
		public override EditorOptionKey<bool> Key => DefaultAvaloniaViewOptions.EnableHighlightCurrentLineId;
	}

	[Export(typeof(EditorOptionDefinition))]
	[Name(DefaultAvaloniaViewOptions.EnableSimpleGraphicsName)]
	sealed class EnableSimpleGraphicsEditorOptionDefinition : AvaloniaViewOptionDefinition<bool> {
		public override bool Default => false;
		public override EditorOptionKey<bool> Key => DefaultAvaloniaViewOptions.EnableSimpleGraphicsId;
	}

	[Export(typeof(EditorOptionDefinition))]
	[Name(DefaultAvaloniaViewOptions.UseReducedOpacityForHighContrastOptionName)]
	sealed class UseReducedOpacityForHighContrastOptionEditorOptionDefinition : EditorOptionDefinition<bool> {
		public override bool Default => false;
		public override EditorOptionKey<bool> Key => DefaultAvaloniaViewOptions.UseReducedOpacityForHighContrastOptionId;
	}

	[Export(typeof(EditorOptionDefinition))]
	[Name(DefaultAvaloniaViewOptions.EnableMouseWheelZoomName)]
	sealed class EnableMouseWheelZoomEditorOptionDefinition : AvaloniaViewOptionDefinition<bool> {
		public override bool Default => true;
		public override EditorOptionKey<bool> Key => DefaultAvaloniaViewOptions.EnableMouseWheelZoomId;
	}

	[Export(typeof(EditorOptionDefinition))]
	[Name(DefaultAvaloniaViewOptions.AppearanceCategoryName)]
	sealed class AppearanceCategoryEditorOptionDefinition : AvaloniaViewOptionDefinition<string> {
		public override string Default => "text";
		public override EditorOptionKey<string> Key => DefaultAvaloniaViewOptions.AppearanceCategory;
	}

	[Export(typeof(EditorOptionDefinition))]
	[Name(DefaultAvaloniaViewOptions.ZoomLevelName)]
	sealed class ZoomLevelEditorOptionDefinition : AvaloniaViewOptionDefinition<double> {
		public override double Default => 100;
		public override EditorOptionKey<double> Key => DefaultAvaloniaViewOptions.ZoomLevelId;
	}
}
