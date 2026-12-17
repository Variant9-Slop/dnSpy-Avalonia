// Copyright (c) AlphaSierraPapa for the SharpDevelop Team (for details please see \doc\copyright.txt)
// This code is distributed under the GNU LGPL (for details please see \doc\license.txt)

using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;

namespace ICSharpCode.TreeView
{
	/// <summary>
	/// Returns the first of the bound values that isn't null, e.g. a node's own brush or else the inherited one.
	/// </summary>
	public class FirstNonNullConverter : IMultiValueConverter
	{
		public static readonly FirstNonNullConverter Instance = new FirstNonNullConverter();

		public object Convert(IList<object> values, Type targetType, object parameter, CultureInfo culture)
		{
			foreach (var value in values) {
				if (value != null && value != AvaloniaProperty.UnsetValue)
					return value;
			}
			return AvaloniaProperty.UnsetValue;
		}
	}
}
