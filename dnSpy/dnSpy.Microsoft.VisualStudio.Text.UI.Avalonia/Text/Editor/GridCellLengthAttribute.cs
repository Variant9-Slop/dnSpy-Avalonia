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
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Utilities;

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// MEF metadata of an <see cref="IAvaloniaTextViewMarginProvider"/> export: the grid cell length the margin
	/// gets in its container, in the unit given by <see cref="GridUnitTypeAttribute"/>.
	/// </summary>
	[MetadataAttribute]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Method | AttributeTargets.Field, AllowMultiple = false)]
	public sealed class GridCellLengthAttribute : SingletonBaseMetadataAttribute {
		/// <summary>
		/// Gets the grid cell length
		/// </summary>
		public double GridCellLength { get; }

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="cellLength">Grid cell length</param>
		public GridCellLengthAttribute(double cellLength) => GridCellLength = cellLength;
	}
}
