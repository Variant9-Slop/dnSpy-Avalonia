/*
    Copyright (C) 2014-2019 de4dot@gmail.com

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
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace dnSpy.AsmEditor.Converters {
	sealed class InstructionOperandTextBoxStyleConverter : IMultiValueConverter {
		public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture) {
			var elem = (Control)values[0]!;
			// No operand while the row is being recycled
			if (values[1] is not bool stringIsSelected)
				return BindingOperations.DoNothing;
			string rsrcName = stringIsSelected ? "CilStringTextBoxStyle" : "CilNumberTextBoxStyle";
			return elem.FindResource(rsrcName);
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => throw new NotImplementedException();
	}
}
