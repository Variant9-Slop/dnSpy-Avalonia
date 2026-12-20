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
using Avalonia.LogicalTree;

namespace dnSpy.Controls {
	static class MeasureHelper {
		/// <summary>
		/// Measures a control that isn't in the tree yet as a logical child of <paramref name="parent"/>. Measured outside the
		/// tree, a control gets no styles, and doesn't get them later either when it's added to the tree.
		/// </summary>
		public static void MeasureAsChildOf(Control element, Control? parent) {
			bool setParent = parent is not null && element.Parent is null;
			if (setParent)
				((ISetLogicalParent)element).SetParent(parent);
			element.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			if (setParent)
				((ISetLogicalParent)element).SetParent(null);
		}
	}
}
