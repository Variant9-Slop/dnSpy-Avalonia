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

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// Attached properties of adornments created from <see cref="IntraTextAdornmentTag"/>s
	/// </summary>
	public static class IntraTextAdornment {
		/// <summary>
		/// true if the adornment is selected. The text view sets it when the selection changes.
		/// </summary>
		public static readonly AttachedProperty<bool> IsSelectedProperty =
			AvaloniaProperty.RegisterAttached<Control, bool>("IsSelected", typeof(IntraTextAdornment));

		/// <summary>
		/// Sets <see cref="IsSelectedProperty"/>
		/// </summary>
		/// <param name="element">Adornment</param>
		/// <param name="isSelected">true if it's selected</param>
		public static void SetIsSelected(Control element, bool isSelected) => element.SetValue(IsSelectedProperty, isSelected);

		/// <summary>
		/// Gets <see cref="IsSelectedProperty"/>
		/// </summary>
		/// <param name="element">Adornment</param>
		/// <returns></returns>
		public static bool GetIsSelected(Control element) => element.GetValue(IsSelectedProperty);
	}
}
