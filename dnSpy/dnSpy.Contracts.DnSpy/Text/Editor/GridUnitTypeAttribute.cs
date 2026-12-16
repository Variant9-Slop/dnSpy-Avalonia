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
using Avalonia.Controls;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// Unit type of the grid cell of a margin created by an <see cref="IAvaloniaTextViewMarginProvider"/>
	/// </summary>
	[MetadataAttribute]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
	public sealed class GridUnitTypeAttribute : SingletonBaseMetadataAttribute {
		/// <summary>
		/// Gets the unit type
		/// </summary>
		public GridUnitType GridUnitType { get; }

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="gridUnitType">Unit type</param>
		public GridUnitTypeAttribute(GridUnitType gridUnitType) => GridUnitType = gridUnitType;
	}
}
