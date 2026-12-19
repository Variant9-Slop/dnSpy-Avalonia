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

using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using dnSpy.Contracts.Extension;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Themes;

namespace dnSpy.AsmEditor.Themes {
	[ExportAutoLoaded(LoadType = AutoLoadedLoadType.BeforeExtensions)]
	sealed class TextEditorResourceColorInitializer : IAutoLoaded {
		readonly IThemeService themeService;

		[ImportingConstructor]
		TextEditorResourceColorInitializer(IThemeService themeService) {
			this.themeService = themeService;
			this.themeService.ThemeChanged += ThemeService_ThemeChanged;
			InitializeResources();
		}

		void ThemeService_ThemeChanged(object? sender, ThemeChangedEventArgs e) => InitializeResources();

		void InitializeResources() {
			var theme = themeService.Theme;

			var resources = new List<KeyValuePair<object, object?>>();
			foreach (var f in typeof(TextColor).GetFields()) {
				if (!f.IsLiteral)
					continue;
				var val = (TextColor)f.GetValue(null)!;
				if (val != TextColor.Last)
					UpdateTextEditorResource(resources, val, f.Name);
			}

			// All keys in one write: each write raises a resources changed notification
			var appResources = Application.Current?.Resources as ResourceDictionary;
			Debug2.Assert(appResources is not null);
			appResources?.SetItems(resources);
		}

		void UpdateTextEditorResource(List<KeyValuePair<object, object?>> resources, TextColor colorType, string name) {
			var theme = themeService.Theme;

			var color = theme.GetTextColor(colorType.ToColorType());
			resources.Add(new KeyValuePair<object, object?>(GetTextInheritedForegroundResourceKey(name), GetBrush(color.Foreground)));
			resources.Add(new KeyValuePair<object, object?>(GetTextInheritedBackgroundResourceKey(name), GetBrush(color.Background)));
			resources.Add(new KeyValuePair<object, object?>(GetTextInheritedFontStyleResourceKey(name), color.FontStyle ?? FontStyle.Normal));
			resources.Add(new KeyValuePair<object, object?>(GetTextInheritedFontWeightResourceKey(name), color.FontWeight ?? FontWeight.Normal));

			color = theme.GetColor(colorType.ToColorType());
			resources.Add(new KeyValuePair<object, object?>(GetInheritedForegroundResourceKey(name), GetBrush(color.Foreground)));
			resources.Add(new KeyValuePair<object, object?>(GetInheritedBackgroundResourceKey(name), GetBrush(color.Background)));
			resources.Add(new KeyValuePair<object, object?>(GetInheritedFontStyleResourceKey(name), color.FontStyle ?? FontStyle.Normal));
			resources.Add(new KeyValuePair<object, object?>(GetInheritedFontWeightResourceKey(name), color.FontWeight ?? FontWeight.Normal));
		}

		static IBrush GetBrush(IBrush? b) => b ?? Brushes.Transparent;
		static string GetTextInheritedForegroundResourceKey(string name) => $"TETextInherited{name}Foreground";
		static string GetTextInheritedBackgroundResourceKey(string name) => $"TETextInherited{name}Background";
		static string GetTextInheritedFontStyleResourceKey(string name) => $"TETextInherited{name}FontStyle";
		static string GetTextInheritedFontWeightResourceKey(string name) => $"TETextInherited{name}FontWeight";
		static string GetInheritedForegroundResourceKey(string name) => $"TEInherited{name}Foreground";
		static string GetInheritedBackgroundResourceKey(string name) => $"TEInherited{name}Background";
		static string GetInheritedFontStyleResourceKey(string name) => $"TEInherited{name}FontStyle";
		static string GetInheritedFontWeightResourceKey(string name) => $"TEInherited{name}FontWeight";
	}
}
