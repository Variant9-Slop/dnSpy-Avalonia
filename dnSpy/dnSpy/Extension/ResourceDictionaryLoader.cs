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
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace dnSpy.Extension {
	/// <summary>
	/// Adds styles and resource dictionaries to the app. Data templates keyed by their data type are also added
	/// to the app's data templates since data templates aren't looked up in resources.
	/// </summary>
	static class ResourceDictionaryLoader {
		/// <summary>
		/// Loads a compiled styles or resource dictionary file and adds it and its type-keyed data templates. A file
		/// with a <see cref="Styles"/> root is added to the app's styles and its templates are read from
		/// <see cref="Styles.Resources"/>; a file with a <see cref="ResourceDictionary"/> root is added to the app's
		/// merged dictionaries.
		/// </summary>
		/// <param name="styles">The app's styles</param>
		/// <param name="mergedDictionaries">Merged dictionaries of the app's resources</param>
		/// <param name="dataTemplates">The app's data templates</param>
		/// <param name="uri">URI of the file, eg. avares://dnSpy/Themes/styles.templates.xaml</param>
		public static void AddResourceFile(IList<IStyle> styles, IList<IResourceProvider> mergedDictionaries, DataTemplates dataTemplates, Uri uri) {
			switch (AvaloniaXamlLoader.Load(uri)) {
			case Styles loadedStyles:
				styles.Add(loadedStyles);
				AddDataTemplates(dataTemplates, loadedStyles.Resources);
				break;
			case IResourceDictionary resourceDictionary:
				mergedDictionaries.Add(resourceDictionary);
				AddDataTemplates(dataTemplates, resourceDictionary);
				break;
			case var other:
				throw new InvalidOperationException($"{uri} must have a Styles or ResourceDictionary root, not {other.GetType()}");
			}
		}

		/// <summary>
		/// Adds the data templates whose keys are their data types. A template added later takes precedence over
		/// an earlier one for the same type, and a template for a derived type over one for a base type.
		/// </summary>
		/// <param name="dataTemplates">The app's data templates</param>
		/// <param name="resourceDictionary">Resource dictionary</param>
		public static void AddDataTemplates(DataTemplates dataTemplates, IResourceDictionary resourceDictionary) {
			// Getting a value creates it, which updates the dictionary
			foreach (var key in resourceDictionary.Keys.ToArray()) {
				if (key is Type type && resourceDictionary.TryGetValue(key, out var value) && value is IDataTemplate template) {
					// A template without a matching DataType would match other types too (all types if it has none)
					if (template is ITypedDataTemplate typed && typed.DataType != type)
						continue;
					Insert(dataTemplates, type, template);
				}
			}
		}

		// The first template that matches is used, and a template also matches derived types, so a template goes before
		// the first one for the same type or a base type
		static void Insert(DataTemplates dataTemplates, Type type, IDataTemplate template) {
			int index = 0;
			for (; index < dataTemplates.Count; index++) {
				if (dataTemplates[index] is ITypedDataTemplate { DataType: { } dataType } && dataType.IsAssignableFrom(type))
					break;
			}
			dataTemplates.Insert(index, template);
		}
	}
}
