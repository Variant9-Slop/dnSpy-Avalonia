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
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.DnSpy.Text.WPF;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Controls {
	[Export(typeof(ITextElementFactory))]
	sealed class TextElementFactoryImpl : ITextElementFactory {
		public Control Create(IClassificationFormatMap classificationFormatMap, string text, IList<TextClassificationTag> tags, TextElementFlags flags) =>
			TextElementFactory.Create(classificationFormatMap, text, tags, flags);
	}

	static class TextElementFactory {
		static TextTrimming GetTextTrimming(TextElementFlags flags) {
			switch (flags & TextElementFlags.TrimmingMask) {
			case TextElementFlags.NoTrimming: return TextTrimming.None;
			case TextElementFlags.CharacterEllipsis: return TextTrimming.CharacterEllipsis;
			case TextElementFlags.WordEllipsis: return TextTrimming.WordEllipsis;
			default: throw new ArgumentOutOfRangeException(nameof(flags));
			}
		}

		static TextWrapping GetTextWrapping(TextElementFlags flags) {
			switch (flags & TextElementFlags.WrapMask) {
			case TextElementFlags.WrapWithOverflow: return TextWrapping.WrapWithOverflow;
			case TextElementFlags.NoWrap: return TextWrapping.NoWrap;
			case TextElementFlags.Wrap: return TextWrapping.Wrap;
			default: throw new ArgumentOutOfRangeException(nameof(flags));
			}
		}

		public static Control Create(IClassificationFormatMap classificationFormatMap, string text, IList<TextClassificationTag> tags, TextElementFlags flags) {
			bool useFastTextBlock = (flags & (TextElementFlags.TrimmingMask | TextElementFlags.WrapMask)) == (TextElementFlags.NoTrimming | TextElementFlags.NoWrap);
			bool filterOutNewLines = (flags & TextElementFlags.FilterOutNewLines) != 0;
			if (tags.Count != 0) {
				if (useFastTextBlock) {
					return new FastTextBlock(new TextSrc {
						text = TextBlockFactory.ToString(WpfUnicodeUtils.ReplaceBadChars(text), filterOutNewLines),
						classificationFormatMap = classificationFormatMap,
						tagsList = tags.ToArray(),
					});
				}

				var propsSpans = tags.Select(a => new TextRunPropertiesAndSpan(a.Span, classificationFormatMap.GetTextProperties(a.ClassificationType)));
				var textBlock = TextBlockFactory.Create(text, classificationFormatMap.DefaultTextProperties, propsSpans, TextBlockFactory.Flags.DisableSetTextBlockFontFamily | TextBlockFactory.Flags.DisableFontSize | (filterOutNewLines ? TextBlockFactory.Flags.FilterOutNewlines : 0));
				textBlock.TextTrimming = GetTextTrimming(flags);
				textBlock.TextWrapping = GetTextWrapping(flags);
				return textBlock;
			}

			Control fwElem;
			if (useFastTextBlock) {
				fwElem = new FastTextBlock() {
					Text = TextBlockFactory.ToString(WpfUnicodeUtils.ReplaceBadChars(text), filterOutNewLines)
				};
			}
			else {
				fwElem = new TextBlock {
					Text = TextBlockFactory.ToString(WpfUnicodeUtils.ReplaceBadChars(text), filterOutNewLines),
					TextTrimming = GetTextTrimming(flags),
					TextWrapping = GetTextWrapping(flags),
				};
			}
			return InitializeDefault(classificationFormatMap, fwElem);
		}

		static Control InitializeDefault(IClassificationFormatMap classificationFormatMap, Control fwElem) {
			var defaultProperties = classificationFormatMap.DefaultTextProperties;
			bool setFontFamily = false;//TODO:
			bool setFontSize = false;//TODO:

			// TextBlock's background isn't TextElement's
			if (!defaultProperties.BackgroundBrushEmpty)
				fwElem.SetValue(fwElem is TextBlock ? TextBlock.BackgroundProperty : TextElement.BackgroundProperty, defaultProperties.BackgroundBrush);
			if (!defaultProperties.ForegroundBrushEmpty)
				fwElem.SetValue(TextElement.ForegroundProperty, defaultProperties.ForegroundBrush);
			if (!defaultProperties.BoldEmpty)
				fwElem.SetValue(TextElement.FontWeightProperty, defaultProperties.Bold ? FontWeight.Bold : FontWeight.Normal);
			if (!defaultProperties.ItalicEmpty)
				fwElem.SetValue(TextElement.FontStyleProperty, defaultProperties.Italic ? FontStyle.Italic : FontStyle.Normal);
			if (!defaultProperties.FontRenderingEmSizeEmpty && setFontSize)
				fwElem.SetValue(TextElement.FontSizeProperty, defaultProperties.FontRenderingEmSize);
			if (!defaultProperties.TextDecorationsEmpty)
				fwElem.SetValue(TextBlock.TextDecorationsProperty, defaultProperties.TextDecorations);
			if (!defaultProperties.TypefaceEmpty && setFontFamily)
				fwElem.SetValue(TextElement.FontFamilyProperty, defaultProperties.Typeface.FontFamily);

			return fwElem;
		}

		// Ki's fast TextSource
		sealed class TextSrc : ITextSource, FastTextBlock.IFastTextSource {
#pragma warning disable CS8618 // Non-nullable field is uninitialized.
			FastTextBlock parent;
			internal string text;
			internal IClassificationFormatMap classificationFormatMap;
			internal TextClassificationTag[] tagsList;
#pragma warning restore CS8618 // Non-nullable field is uninitialized.

			sealed class TextProps : TextRunProperties {
#pragma warning disable CS8618 // Non-nullable field is uninitialized.
				internal IBrush? background;
				internal IBrush? foreground;
				internal Typeface typeface;
				internal double fontSize;
				internal TextDecorationCollection? textDecorations;
#pragma warning restore CS8618 // Non-nullable field is uninitialized.

				public override IBrush? BackgroundBrush => background;
				public override CultureInfo CultureInfo => CultureInfo.CurrentUICulture;
				public override double FontRenderingEmSize => fontSize;
				public override IBrush? ForegroundBrush => foreground;
				public override TextDecorationCollection? TextDecorations => textDecorations;
				public override Typeface Typeface => typeface;
			}

			public void UpdateParent(FastTextBlock ftb) => parent = ftb;
			public ITextSource Source => this;

			TextRunProperties GetDefaultTextRunProperties() => new TextProps {
				background = parent.GetValue(FastTextBlock.BackgroundProperty),
				foreground = TextElement.GetForeground(parent),
				typeface = new Typeface(
										TextElement.GetFontFamily(parent),
										TextElement.GetFontStyle(parent),
										TextElement.GetFontWeight(parent),
										TextElement.GetFontStretch(parent)
										),
				fontSize = TextElement.GetFontSize(parent),
			};

			int GetStartIndex(int position) {
				var list = tagsList;
				int lo = 0, hi = list.Length - 1;
				while (lo <= hi) {
					int index = (lo + hi) / 2;

					var spanData = list[index];
					if (position < spanData.Span.Start)
						hi = index - 1;
					else if (position >= spanData.Span.End)
						lo = index + 1;
					else {
						if (index > 0 && list[index - 1].Span.End == position)
							return index - 1;
						return index;
					}
				}
				if ((uint)hi < (uint)list.Length && list[hi].Span.End == position)
					return hi;
				return lo < list.Length ? lo : -1;
			}

			public TextRun GetTextRun(int textSourceCharacterIndex) {
				var index = textSourceCharacterIndex;

				if (index >= text.Length)
					return new TextEndOfParagraph(1);

				char c = text[index];
				if (c == '\r' || c == '\n' || c == '\u0085' || c == '\u2028' || c == '\u2029') {
					int nlLen = c == '\r' && index + 1 < text.Length && text[index + 1] == '\n' ? 2 : 1;
					return new TextEndOfParagraph(nlLen);
				}

				int collIndex = GetStartIndex(index);
				Debug.Assert(collIndex >= 0);
				if (collIndex < 0)
					return new TextCharacters(text.Substring(index), GetDefaultTextRunProperties());

				var info = tagsList[collIndex];
				if (info.Span.End == index) {
					Debug.Assert(collIndex + 1 < tagsList.Length);
					if (collIndex + 1 >= tagsList.Length)
						return new TextCharacters(text.Substring(index), GetDefaultTextRunProperties());
					info = tagsList[collIndex + 1];
				}

				int endIndex = info.Span.End;

				int nlIndex = text.IndexOfAny(LineConstants.newLineChars, index, endIndex - index);
				if (nlIndex > 0)
					endIndex = nlIndex;

				var props = classificationFormatMap.GetTextProperties(info.ClassificationType);

				var tokenText = text.Substring(index, endIndex - index);

				var textProps = new TextProps();
				textProps.fontSize = TextElement.GetFontSize(parent);

				textProps.foreground = (props.ForegroundBrushEmpty ? null : props.ForegroundBrush) ?? TextElement.GetForeground(parent);
				textProps.background = (props.BackgroundBrushEmpty ? null : props.BackgroundBrush) ?? parent.GetValue(FastTextBlock.BackgroundProperty);

				textProps.textDecorations = props.TextDecorationsEmpty ? null : props.TextDecorations;

				textProps.typeface = new Typeface(
					TextElement.GetFontFamily(parent),
					(props.ItalicEmpty ? (FontStyle?)null : FontStyle.Italic) ?? TextElement.GetFontStyle(parent),
					(props.BoldEmpty ? (FontWeight?)null : FontWeight.Bold) ?? TextElement.GetFontWeight(parent),
					TextElement.GetFontStretch(parent)
				);

				return new TextCharacters(tokenText.Length == 0 ? " " : tokenText, textProps);
			}

			public bool GetNextLineIndex(ref int index) {
				if (index >= text.Length || index < 0)
					return false;
				index = text.IndexOfAny(LineConstants.newLineChars, index);
				if (index < 0)
					return false;
				if (text[index] == '\r' && index + 1 < text.Length && text[index + 1] == '\n')
					index++;
				index++;
				return true;
			}
		}
	}
}
