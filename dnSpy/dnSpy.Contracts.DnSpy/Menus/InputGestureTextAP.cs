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

namespace dnSpy.Contracts.Menus {
	/// <summary>
	/// The shortcut text that a <see cref="MenuItem"/> shows next to its header, eg. "Ctrl+C" or "Dbl Click". dnSpy's
	/// <see cref="MenuItem"/> control theme shows it.
	/// </summary>
	public sealed class InputGestureTextAP : AvaloniaObject {
		/// <summary>
		/// Input gesture text property
		/// </summary>
		public static readonly AttachedProperty<string?> InputGestureTextProperty = AvaloniaProperty.RegisterAttached<InputGestureTextAP, MenuItem, string?>(
			"InputGestureText");

		/// <summary>
		/// Writes a new input gesture text
		/// </summary>
		/// <param name="element">Target</param>
		/// <param name="value">New value</param>
		public static void SetInputGestureText(MenuItem element, string? value) => element.SetValue(InputGestureTextProperty, value);

		/// <summary>
		/// Gets the input gesture text
		/// </summary>
		/// <param name="element">Element</param>
		/// <returns></returns>
		public static string? GetInputGestureText(MenuItem element) => element.GetValue(InputGestureTextProperty);
	}
}
