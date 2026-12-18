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

using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace dnSpy.Contracts.Controls {
	/// <summary>
	/// The list box used by dnSpy and its extensions. Enter isn't used to select the focused item, so commands bound to
	/// Enter and a dialog's default button get it, as with WPF's <c>ListBox</c>. It uses <see cref="ListBox"/>'s theme.
	/// </summary>
	public class DsListBox : ListBox {
		/// <inheritdoc/>
		protected override Type StyleKeyOverride => typeof(ListBox);

		/// <inheritdoc/>
		protected override bool ShouldTriggerSelection(Visual selectable, KeyEventArgs eventArgs) =>
			eventArgs.Key != Key.Enter && base.ShouldTriggerSelection(selectable, eventArgs);
	}
}
