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

using System.Globalization;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Classification {
	static class ClassificationFontUtils {
		public static void CopyTo(ResourceDictionary dict, TextFormattingRunProperties textProps) {
			dict.Clear();
			if (!textProps.TypefaceEmpty)
				dict[ClassificationFormatDefinition.TypefaceId] = textProps.Typeface;
			if (!textProps.CultureInfoEmpty)
				dict[ClassificationFormatDefinition.CultureInfoId] = textProps.CultureInfo;
			if (!textProps.FontHintingEmSizeEmpty)
				dict[ClassificationFormatDefinition.FontHintingSizeId] = textProps.FontHintingEmSize;
			if (!textProps.FontRenderingEmSizeEmpty)
				dict[ClassificationFormatDefinition.FontRenderingSizeId] = textProps.FontRenderingEmSize;
			if (!textProps.BackgroundBrushEmpty) {
				dict[EditorFormatDefinition.BackgroundBrushId] = textProps.BackgroundBrush;
				if (textProps.BackgroundBrush.Opacity < 1)
					dict[ClassificationFormatDefinition.BackgroundOpacityId] = textProps.BackgroundBrush.Opacity;
			}
			if (!textProps.BackgroundOpacityEmpty)
				dict[ClassificationFormatDefinition.BackgroundOpacityId] = textProps.BackgroundOpacity;
			if (!textProps.ForegroundBrushEmpty) {
				dict[EditorFormatDefinition.ForegroundBrushId] = textProps.ForegroundBrush;
				if (textProps.ForegroundBrush.Opacity < 1)
					dict[ClassificationFormatDefinition.ForegroundOpacityId] = textProps.ForegroundBrush.Opacity;
			}
			if (!textProps.ForegroundOpacityEmpty)
				dict[ClassificationFormatDefinition.ForegroundOpacityId] = textProps.ForegroundOpacity;
			if (!textProps.BoldEmpty)
				dict[ClassificationFormatDefinition.IsBoldId] = textProps.Bold;
			if (!textProps.ItalicEmpty)
				dict[ClassificationFormatDefinition.IsItalicId] = textProps.Italic;
			if (!textProps.TextDecorationsEmpty)
				dict[ClassificationFormatDefinition.TextDecorationsId] = textProps.TextDecorations;
		}

		public static void CopyTo(ResourceDictionary target, ResourceDictionary source) {
			target.Clear();
			foreach (var key in source.Keys)
				target[key] = source[key];
		}

		public static TextFormattingRunProperties Create(ResourceDictionary dict) {
			var foreground = GetBrush(dict, EditorFormatDefinition.ForegroundBrushId, EditorFormatDefinition.ForegroundColorId, ClassificationFormatDefinition.ForegroundOpacityId, null, Brushes.Black);
			var background = GetBrush(dict, EditorFormatDefinition.BackgroundBrushId, EditorFormatDefinition.BackgroundColorId, ClassificationFormatDefinition.BackgroundOpacityId, ClassificationFormatDefinition.DefaultBackgroundOpacity, null);
			Typeface typeface = GetTypeface(dict);
			double? size = dict[ClassificationFormatDefinition.FontRenderingSizeId] as double? ?? 16;
			double? hintingSize = dict[ClassificationFormatDefinition.FontHintingSizeId] as double?;
			var textDecorations = dict[ClassificationFormatDefinition.TextDecorationsId] as TextDecorationCollection;
			var cultureInfo = dict[ClassificationFormatDefinition.CultureInfoId] as CultureInfo;
			var textRunProps = TextFormattingRunProperties.CreateTextFormattingRunProperties(foreground, background, typeface, size, hintingSize, textDecorations, cultureInfo);
			var isItalic = dict[ClassificationFormatDefinition.IsItalicId] as bool?;
			if (isItalic is not null)
				textRunProps = textRunProps.SetItalic(isItalic.Value);
			var isBold = dict[ClassificationFormatDefinition.IsBoldId] as bool?;
			if (isBold is not null)
				textRunProps = textRunProps.SetBold(isBold.Value);
			double? opacity;
			if (foreground is null && (opacity = dict[ClassificationFormatDefinition.ForegroundOpacityId] as double?) is not null)
				textRunProps = textRunProps.SetForegroundOpacity(opacity.Value);
			if (background is null && (opacity = dict[ClassificationFormatDefinition.BackgroundOpacityId] as double?) is not null)
				textRunProps = textRunProps.SetBackgroundOpacity(opacity.Value);
			return textRunProps;
		}

		static IBrush? GetBrush(ResourceDictionary dict, string brushId, string colorId, string opacityId, double? defaultOpacity, IBrush? defaultBrush) {
			var brush = dict[brushId] as IBrush;
			if (brush is null) {
				var color = dict[colorId] as Color?;
				if (color is not null)
					brush = new ImmutableSolidColorBrush(color.Value);
			}
			if (brush is null)
				brush = defaultBrush;
			if (brush is null)
				return brush;

			var opacity = dict[opacityId] as double? ?? defaultOpacity;
			if (opacity is not null && brush is ISolidColorBrush solidBrush)
				brush = new ImmutableSolidColorBrush(solidBrush.Color, opacity.Value, solidBrush.Transform?.ToImmutable(), solidBrush.RelativeTransform?.ToImmutable());

			return brush.ToImmutable();
		}

		static Typeface GetTypeface(ResourceDictionary dict) {
			var typeface = dict[ClassificationFormatDefinition.TypefaceId] as Typeface? ?? new Typeface(defaultFontFamily, FontStyle.Normal, FontWeight.Normal, FontStretch.Normal);
			var isBold = dict[ClassificationFormatDefinition.IsBoldId] as bool?;
			var isItalic = dict[ClassificationFormatDefinition.IsItalicId] as bool?;
			var fontStyle = isItalic ?? false ? FontStyle.Italic : FontStyle.Normal;
			var fontWeight = isBold ?? false ? FontWeight.Bold : FontWeight.Normal;
			if (typeface.Style != fontStyle || typeface.Weight != fontWeight)
				typeface = new Typeface(typeface.FontFamily, fontStyle, fontWeight, typeface.Stretch);
			return typeface;
		}
		static readonly FontFamily defaultFontFamily = new FontFamily("Consolas");

		public static ResourceDictionary CreateResourceDictionary(ResourceDictionary dict, string[] propsToCopy) {
			var res = new ResourceDictionary();
			foreach (var key in propsToCopy) {
				if (dict.ContainsKey(key))
					res[key] = dict[key];
			}
			return res;
		}

		public static void Merge(ResourceDictionary lowPrioSource, ResourceDictionary hiPrioDest) {
			foreach (var key in lowPrioSource.Keys) {
				if (!hiPrioDest.ContainsKey(key))
					hiPrioDest[key] = lowPrioSource[key];
			}
		}
	}
}
