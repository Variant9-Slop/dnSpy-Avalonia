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

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// Predefined adornment layer names
	/// </summary>
	public static class PredefinedAdornmentLayers {
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
		public const string Outlining = "Outlining";
		public const string Squiggle = "Squiggle";
		public const string Selection = "SelectionAndProvisionHighlight";
		public const string Caret = "Caret";
		public const string Text = "Text";
		public const string TextMarker = "TextMarker";
		public const string CurrentLineHighlighter = "CurrentLineHighlighter";
		public const string DifferenceChanges = "DifferenceChanges";
		public const string DifferenceWordChanges = "DifferenceWordChanges";
		public const string DifferenceSpace = "DifferenceSpace";
		public const string InterLine = "Inter Line Adornment";
		public const string BraceCompletion = "BraceCompletion";
		public const string BlockStructure = "BlockStructure";
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
	}
}
