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
using System.Globalization;
using Avalonia.Data.Converters;
using dnSpy.Contracts.TreeView;
using dnSpy.Debugger.Evaluation.ViewModel;

namespace dnSpy.Debugger.Evaluation.UI {
	/// <summary>
	/// Converts a row of the variables window's tree to the <see cref="ValueNode"/> it shows
	/// </summary>
	sealed class VariablesWindowNodeConverter : IValueConverter {
		/// <summary>
		/// The tree whose rows are converted
		/// </summary>
		public ITreeView? TreeView { get; set; }

		public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => TreeView?.FromImplNode(value) as ValueNode;
		public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
	}
}
