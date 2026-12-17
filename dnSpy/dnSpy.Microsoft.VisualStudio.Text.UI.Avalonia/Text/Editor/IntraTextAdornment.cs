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

using Avalonia;
using Avalonia.Controls;

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// Selection state of the controls shown by <see cref="IntraTextAdornmentTag"/>s. The view updates it on each adornment
	/// whenever the selection changes; an adornment can bind to or style on it to look selected.
	/// </summary>
	public static class IntraTextAdornment {
		/// <summary>
		/// true if the adornment's text span is selected. Only the adornment control itself has a value.
		/// </summary>
		public static readonly AttachedProperty<bool> IsSelectedProperty =
			AvaloniaProperty.RegisterAttached<Control, bool>("IsSelected", typeof(IntraTextAdornment));

		/// <summary>
		/// Marks an adornment as selected or not selected
		/// </summary>
		/// <param name="element">Adornment control</param>
		/// <param name="isSelected">New value</param>
		public static void SetIsSelected(Control element, bool isSelected) => element.SetValue(IsSelectedProperty, isSelected);

		/// <summary>
		/// Checks whether an adornment is selected
		/// </summary>
		/// <param name="element">Adornment control</param>
		/// <returns></returns>
		public static bool GetIsSelected(Control element) => element.GetValue(IsSelectedProperty);
	}
}
