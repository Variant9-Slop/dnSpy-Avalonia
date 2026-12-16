/*
	Copyright (c) 2015 Ki

	Permission is hereby granted, free of charge, to any person obtaining a copy
	of this software and associated documentation files (the "Software"), to deal
	in the Software without restriction, including without limitation the rights
	to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
	copies of the Software, and to permit persons to whom the Software is
	furnished to do so, subject to the following conditions:

	The above copyright notice and this permission notice shall be included in
	all copies or substantial portions of the Software.

	THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
	IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
	FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
	AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
	LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
	OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
	THE SOFTWARE.
*/

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using dnSpy.Contracts.Text;

namespace dnSpy.Contracts.Controls {
	sealed class FastTextBlock : Control {
		public interface IFastTextSource {
			void UpdateParent(FastTextBlock ftb);
			ITextSource Source { get; }
			bool GetNextLineIndex(ref int index);
		}

		public string Text {
			get => GetValue(TextProperty);
			set => SetValue(TextProperty, value);
		}

		public FastTextBlock()
			: this(new TextSrc()) {
		}

		public FastTextBlock(IFastTextSource src) {
			this.src = src;
		}

		public static readonly StyledProperty<string> TextProperty;
		public static readonly AttachedProperty<FontFamily> FontFamilyProperty;
		public static readonly AttachedProperty<FontStyle> FontStyleProperty;
		public static readonly AttachedProperty<FontWeight> FontWeightProperty;
		public static readonly AttachedProperty<FontStretch> FontStretchProperty;
		public static readonly AttachedProperty<double> FontSizeProperty;
		public static readonly AttachedProperty<IBrush?> ForegroundProperty;
		public static readonly StyledProperty<IBrush?> BackgroundProperty;

		static FastTextBlock() {
			TextProperty = AvaloniaProperty.Register<FastTextBlock, string>(nameof(Text), "");
			FontFamilyProperty = TextElement.FontFamilyProperty.AddOwner<FastTextBlock>();
			FontStyleProperty = TextElement.FontStyleProperty.AddOwner<FastTextBlock>();
			FontWeightProperty = TextElement.FontWeightProperty.AddOwner<FastTextBlock>();
			FontStretchProperty = TextElement.FontStretchProperty.AddOwner<FastTextBlock>();
			FontSizeProperty = TextElement.FontSizeProperty.AddOwner<FastTextBlock>();
			ForegroundProperty = TextElement.ForegroundProperty.AddOwner<FastTextBlock>();
			BackgroundProperty = TextElement.BackgroundProperty.AddOwner<FastTextBlock>();
			AffectsMeasure<FastTextBlock>(TextProperty, FontFamilyProperty, FontStyleProperty, FontWeightProperty, FontStretchProperty, FontSizeProperty);
			AffectsRender<FastTextBlock>(TextProperty, FontFamilyProperty, FontStyleProperty, FontWeightProperty, FontStretchProperty, FontSizeProperty, ForegroundProperty, BackgroundProperty);
		}

		static int H(object? obj) => obj is null ? 0 : obj.GetHashCode();

		int CacheHash() {
			int hash = 17;
			hash = hash * 23 + H(GetValue(TextProperty));
			hash = hash * 23 + H(GetValue(FontFamilyProperty));
			hash = hash * 23 + H(GetValue(FontStyleProperty));
			hash = hash * 23 + H(GetValue(FontWeightProperty));
			hash = hash * 23 + H(GetValue(FontStretchProperty));
			hash = hash * 23 + H(GetValue(FontSizeProperty));
			hash = hash * 23 + H(GetValue(ForegroundProperty));
			hash = hash * 23 + H(GetValue(BackgroundProperty));
			hash = hash * 23 + H(FlowDirection);
			hash = hash * 23 + H(CultureInfo.CurrentUICulture);
			return hash;
		}

		int cache;

		class TextProps : TextRunProperties {
			readonly FastTextBlock tb;

			public TextProps(FastTextBlock tb) => this.tb = tb;

			public override IBrush? BackgroundBrush => tb.GetValue(BackgroundProperty);
			public override CultureInfo CultureInfo => CultureInfo.CurrentUICulture;
			public override double FontRenderingEmSize => tb.GetValue(FontSizeProperty);
			public override IBrush? ForegroundBrush => tb.GetValue(ForegroundProperty);
			public override TextDecorationCollection? TextDecorations => null;
			public override Typeface Typeface => tb.GetTypeface();
		}

		class TextSrc : ITextSource, IFastTextSource {
#pragma warning disable CS8618 // Non-nullable field is uninitialized.
			string text;
			TextProps props;
#pragma warning restore CS8618 // Non-nullable field is uninitialized.

			public TextRun GetTextRun(int textSourceCharacterIndex) {
				Debug2.Assert(text is not null);
				Debug2.Assert(props is not null);
				if (textSourceCharacterIndex >= text.Length) {
					return new TextEndOfParagraph(1);
				}
				return new TextCharacters(text.AsMemory(textSourceCharacterIndex), props);
			}

			public void UpdateParent(FastTextBlock ftb) {
				text = ftb.Text;
				props = new TextProps(ftb);
			}

			public ITextSource Source => this;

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

		sealed class ParaProps : TextParagraphProperties {
			readonly FastTextBlock tb;
			readonly TextProps props;

			public ParaProps(FastTextBlock tb) {
				this.tb = tb;
				props = new TextProps(tb);
			}

			public override TextRunProperties DefaultTextRunProperties => props;
			public override bool FirstLineInParagraph => false;
			public override FlowDirection FlowDirection => tb.FlowDirection;
			public override double Indent => 0;
			public override double LineHeight => 0;
			public override TextAlignment TextAlignment => TextAlignment.Left;
			public override TextWrapping TextWrapping => TextWrapping.NoWrap;
		}

		TextLine? line = null;
		List<TextLine>? lines = null;

		Typeface GetTypeface() {
			var fontFamily = GetValue(FontFamilyProperty);
			var fontStrech = GetValue(FontStretchProperty);
			var fontStyle = GetValue(FontStyleProperty);
			var fontWeight = GetValue(FontWeightProperty);
			return new Typeface(fontFamily, fontStyle, fontWeight, fontStrech);
		}

		readonly IFastTextSource src;

		void MakeNewText() {
			var fmt = TextFormatter.Current;

			line?.Dispose();
			lines?.Clear();

			src.UpdateParent(this);

			var paragraphProperties = new ParaProps(this);
			line = fmt.FormatLine(src.Source, 0, 0, paragraphProperties, null);

			var lastLine = line;
			int index = 0;
			while (GetNextLineIndex(lastLine, ref index)) {
				if (line is not null) {
					lines ??= new List<TextLine>();
					lines.Add(line);
					line = null;
				}
				// lines should not be empty at this point!
				lastLine = fmt.FormatLine(src.Source, index, 0, paragraphProperties, null)!;
				lines!.Add(lastLine);
			}
		}

		// The formatter also ends a line at a mandatory break inside a text run (UAX #14, eg. VT and FF, which the source
		// doesn't know). Such a line didn't end at a TextEndOfLine from the source: the next line starts where it ends.
		bool GetNextLineIndex(TextLine? lastLine, ref int index) {
			if (lastLine is not null && lastLine.TextLineBreak?.TextEndOfLine is null && lastLine.Length > 0) {
				index += lastLine.Length;
				return true;
			}
			return src.GetNextLineIndex(ref index);
		}

		void EnsureText() {
			var hash = CacheHash();
			if (cache != hash || line is null) {
				cache = hash;
				MakeNewText();
			}
		}

		protected override Size MeasureOverride(Size availableSize) {
			EnsureText();
			if (line is not null)
				return new Size(line.Width, line.Height);

			Debug2.Assert(lines is not null);
			double width = 0, height = 0;
			for (int i = 0; i < lines.Count; i++) {
				var textLine = lines[i];
				width = Math.Max(width, textLine.Width);
				height += textLine.Height;
			}
			return new Size(width, height);
		}

		public override void Render(DrawingContext drawingContext) {
			EnsureText();
			if (line is not null) {
				line.Draw(drawingContext, new Point(0, 0));
				return;
			}
			Debug2.Assert(lines is not null);
			double y = 0;
			for (int i = 0; i < lines.Count; i++) {
				var textLine = lines[i];
				textLine.Draw(drawingContext, new Point(0, y));
				y += textLine.Height;
			}
		}
	}
}
