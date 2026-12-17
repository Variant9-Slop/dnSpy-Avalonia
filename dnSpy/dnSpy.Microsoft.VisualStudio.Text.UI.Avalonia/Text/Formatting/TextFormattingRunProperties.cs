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
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Media.TextFormatting;

namespace Microsoft.VisualStudio.Text.Formatting {
	/// <summary>
	/// Text run properties of classified text: an immutable set of optional formatting properties.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Each property is either set or empty (<c>*Empty</c> is true). Format maps merge the properties of a
	/// classification type with those of its base types and only copy the ones that are set, so the two states
	/// must stay apart. The getters return a default for an empty property, so an instance can be passed to
	/// Avalonia's text formatter as it is: a transparent brush for an empty foreground or background (Avalonia
	/// draws neither the text nor its background of a run whose foreground brush is null), 0 for an empty hinting
	/// size. An empty rendering size reads as 16 (12 points), not 0: a run with em size 0 has no height and draws nothing.
	/// </para>
	/// <para>
	/// <c>Set*</c> and <c>Clear*</c> return a new instance; an instance never changes. Brushes are stored
	/// immutable (<see cref="BrushExtensions.ToImmutable(IBrush)"/>), so instances can be shared between
	/// controls and threads. Text decorations are the exception: see <see cref="TextDecorations"/>.
	/// </para>
	/// <para>
	/// Equality is value equality over every property, including whether it's set. Caches keyed by run properties
	/// and code that skips an update when an equal value is set rely on it. It replaces <see cref="TextRunProperties"/>'
	/// own value equality, which ignores bold, italic, the opacities, the hinting size and whether a property is set.
	/// Avalonia's text formatter doesn't compare run properties for equality: it shapes adjacent runs together when their
	/// size, typeface and baseline alignment match.
	/// </para>
	/// <para>
	/// <see cref="Bold"/> and <see cref="Italic"/> are stored beside the typeface and don't change it: a format map
	/// that wants bold text puts a bold weight into the typeface it sets.
	/// </para>
	/// </remarks>
	public sealed class TextFormattingRunProperties : TextRunProperties, IEquatable<TextRunProperties>, IEquatable<TextFormattingRunProperties> {
		// 12 points in device-independent pixels
		const double DefaultFontRenderingEmSize = 16;

		IBrush foregroundBrush;
		IBrush backgroundBrush;
		Typeface? typeface;
		double? fontRenderingEmSize;
		double? fontHintingEmSize;
		TextDecorationCollection textDecorations;
		CultureInfo cultureInfo;
		double? foregroundOpacity;
		double? backgroundOpacity;
		bool? bold;
		bool? italic;

		TextFormattingRunProperties() { }

		TextFormattingRunProperties(TextFormattingRunProperties other) {
			foregroundBrush = other.foregroundBrush;
			backgroundBrush = other.backgroundBrush;
			typeface = other.typeface;
			fontRenderingEmSize = other.fontRenderingEmSize;
			fontHintingEmSize = other.fontHintingEmSize;
			textDecorations = other.textDecorations;
			cultureInfo = other.cultureInfo;
			foregroundOpacity = other.foregroundOpacity;
			backgroundOpacity = other.backgroundOpacity;
			bold = other.bold;
			italic = other.italic;
		}

		/// <summary>
		/// Creates an instance with every property empty
		/// </summary>
		/// <returns></returns>
		public static TextFormattingRunProperties CreateTextFormattingRunProperties() => new TextFormattingRunProperties();

		/// <summary>
		/// Creates an instance with a typeface, a size and a solid foreground color
		/// </summary>
		/// <param name="typeface">Typeface</param>
		/// <param name="size">Font rendering em size, a positive number</param>
		/// <param name="foreground">Foreground color</param>
		/// <returns></returns>
		public static TextFormattingRunProperties CreateTextFormattingRunProperties(Typeface typeface, double size, Color foreground) =>
			new TextFormattingRunProperties {
				typeface = typeface,
				fontRenderingEmSize = CheckSize(size, nameof(size)),
				foregroundBrush = new ImmutableSolidColorBrush(foreground),
			};

		/// <summary>
		/// Creates an instance. A null argument leaves its property empty.
		/// </summary>
		/// <param name="foreground">Foreground brush or null</param>
		/// <param name="background">Background brush or null</param>
		/// <param name="typeface">Typeface or null</param>
		/// <param name="size">Font rendering em size, a positive number, or null</param>
		/// <param name="hintingSize">Font hinting em size, a positive number, or null</param>
		/// <param name="textDecorations">Text decorations or null</param>
		/// <param name="cultureInfo">Culture or null</param>
		/// <returns></returns>
		public static TextFormattingRunProperties CreateTextFormattingRunProperties(IBrush foreground, IBrush background, Typeface? typeface, double? size, double? hintingSize, TextDecorationCollection textDecorations, CultureInfo cultureInfo) =>
			new TextFormattingRunProperties {
				foregroundBrush = foreground?.ToImmutable(),
				backgroundBrush = background?.ToImmutable(),
				typeface = typeface,
				fontRenderingEmSize = size is double s ? CheckSize(s, nameof(size)) : null,
				fontHintingEmSize = hintingSize is double h ? CheckSize(h, nameof(hintingSize)) : null,
				textDecorations = textDecorations,
				cultureInfo = cultureInfo,
			};

		static double CheckSize(double size, string paramName) {
			if (!(size > 0) || double.IsInfinity(size))
				throw new ArgumentOutOfRangeException(paramName);
			return size;
		}

		static double CheckOpacity(double opacity, string paramName) {
			if (!(opacity >= 0 && opacity <= 1))
				throw new ArgumentOutOfRangeException(paramName);
			return opacity;
		}

		/// <summary>
		/// Gets the foreground brush, or a transparent brush if it's empty
		/// </summary>
		public override IBrush ForegroundBrush => foregroundBrush ?? Brushes.Transparent;

		/// <summary>
		/// Gets the background brush, or a transparent brush if it's empty
		/// </summary>
		public override IBrush BackgroundBrush => backgroundBrush ?? Brushes.Transparent;

		/// <summary>
		/// Gets the typeface, or <see cref="Typeface.Default"/> if it's empty
		/// </summary>
		public override Typeface Typeface => typeface ?? Typeface.Default;

		/// <summary>
		/// Gets the font rendering em size, or 16 (12 points) if it's empty
		/// </summary>
		public override double FontRenderingEmSize => fontRenderingEmSize ?? DefaultFontRenderingEmSize;

		/// <summary>
		/// Gets the font hinting em size, or 0 if it's empty. Avalonia's text formatter doesn't use it.
		/// </summary>
		public double FontHintingEmSize => fontHintingEmSize ?? 0;

		/// <summary>
		/// Gets the text decorations, or null if they're empty
		/// </summary>
		/// <remarks>
		/// Avalonia's <see cref="TextDecoration"/>s are thread-affine and can't be frozen, and
		/// <see cref="Avalonia.Media.TextDecorations.Underline"/> and its siblings are created per thread.
		/// Create the collection on the UI thread and use run properties that have one on the UI thread only.
		/// </remarks>
		public override TextDecorationCollection TextDecorations => textDecorations;

		/// <summary>
		/// Gets the culture, or <see cref="CultureInfo.CurrentCulture"/> if it's empty
		/// </summary>
		public override CultureInfo CultureInfo => cultureInfo ?? CultureInfo.CurrentCulture;

		/// <summary>
		/// Gets the foreground opacity, or 1 if it's empty. It's stored beside <see cref="ForegroundBrush"/>, which
		/// isn't changed by it.
		/// </summary>
		public double ForegroundOpacity => foregroundOpacity ?? 1;

		/// <summary>
		/// Gets the background opacity, or 1 if it's empty. It's stored beside <see cref="BackgroundBrush"/>, which
		/// isn't changed by it.
		/// </summary>
		public double BackgroundOpacity => backgroundOpacity ?? 1;

		/// <summary>
		/// Gets the bold flag, or false if it's empty
		/// </summary>
		public bool Bold => bold ?? false;

		/// <summary>
		/// Gets the italic flag, or false if it's empty
		/// </summary>
		public bool Italic => italic ?? false;

		/// <summary>true if the foreground brush is empty</summary>
		public bool ForegroundBrushEmpty => foregroundBrush is null;
		/// <summary>true if the background brush is empty</summary>
		public bool BackgroundBrushEmpty => backgroundBrush is null;
		/// <summary>true if the typeface is empty</summary>
		public bool TypefaceEmpty => typeface is null;
		/// <summary>true if the font rendering em size is empty</summary>
		public bool FontRenderingEmSizeEmpty => fontRenderingEmSize is null;
		/// <summary>true if the font hinting em size is empty</summary>
		public bool FontHintingEmSizeEmpty => fontHintingEmSize is null;
		/// <summary>true if the text decorations are empty</summary>
		public bool TextDecorationsEmpty => textDecorations is null;
		/// <summary>true if the culture is empty</summary>
		public bool CultureInfoEmpty => cultureInfo is null;
		/// <summary>true if the foreground opacity is empty</summary>
		public bool ForegroundOpacityEmpty => foregroundOpacity is null;
		/// <summary>true if the background opacity is empty</summary>
		public bool BackgroundOpacityEmpty => backgroundOpacity is null;
		/// <summary>true if the bold flag is empty</summary>
		public bool BoldEmpty => bold is null;
		/// <summary>true if the italic flag is empty</summary>
		public bool ItalicEmpty => italic is null;

		/// <summary>
		/// Returns a copy with the foreground brush set
		/// </summary>
		/// <param name="brush">Brush, it's stored immutable</param>
		/// <returns></returns>
		public TextFormattingRunProperties SetForegroundBrush(IBrush brush) {
			if (brush is null)
				throw new ArgumentNullException(nameof(brush));
			return new TextFormattingRunProperties(this) { foregroundBrush = brush.ToImmutable() };
		}

		/// <summary>
		/// Returns a copy with the foreground brush set to a solid color brush
		/// </summary>
		/// <param name="foreground">Color</param>
		/// <returns></returns>
		public TextFormattingRunProperties SetForeground(Color foreground) =>
			new TextFormattingRunProperties(this) { foregroundBrush = new ImmutableSolidColorBrush(foreground) };

		/// <summary>
		/// Returns a copy with the background brush set
		/// </summary>
		/// <param name="brush">Brush, it's stored immutable</param>
		/// <returns></returns>
		public TextFormattingRunProperties SetBackgroundBrush(IBrush brush) {
			if (brush is null)
				throw new ArgumentNullException(nameof(brush));
			return new TextFormattingRunProperties(this) { backgroundBrush = brush.ToImmutable() };
		}

		/// <summary>
		/// Returns a copy with the background brush set to a solid color brush
		/// </summary>
		/// <param name="background">Color</param>
		/// <returns></returns>
		public TextFormattingRunProperties SetBackground(Color background) =>
			new TextFormattingRunProperties(this) { backgroundBrush = new ImmutableSolidColorBrush(background) };

		/// <summary>
		/// Returns a copy with the typeface set
		/// </summary>
		/// <param name="typeface">Typeface</param>
		/// <returns></returns>
		public TextFormattingRunProperties SetTypeface(Typeface typeface) =>
			new TextFormattingRunProperties(this) { typeface = typeface };

		/// <summary>
		/// Returns a copy with the font rendering em size set
		/// </summary>
		/// <param name="renderingSize">Size, a positive number</param>
		/// <returns></returns>
		public TextFormattingRunProperties SetFontRenderingEmSize(double renderingSize) =>
			new TextFormattingRunProperties(this) { fontRenderingEmSize = CheckSize(renderingSize, nameof(renderingSize)) };

		/// <summary>
		/// Returns a copy with the font hinting em size set
		/// </summary>
		/// <param name="hintingSize">Size, a positive number</param>
		/// <returns></returns>
		public TextFormattingRunProperties SetFontHintingEmSize(double hintingSize) =>
			new TextFormattingRunProperties(this) { fontHintingEmSize = CheckSize(hintingSize, nameof(hintingSize)) };

		/// <summary>
		/// Returns a copy with the text decorations set
		/// </summary>
		/// <param name="textDecorations">Text decorations, see <see cref="TextDecorations"/></param>
		/// <returns></returns>
		public TextFormattingRunProperties SetTextDecorations(TextDecorationCollection textDecorations) {
			if (textDecorations is null)
				throw new ArgumentNullException(nameof(textDecorations));
			return new TextFormattingRunProperties(this) { textDecorations = textDecorations };
		}

		/// <summary>
		/// Returns a copy with the culture set
		/// </summary>
		/// <param name="cultureInfo">Culture</param>
		/// <returns></returns>
		public TextFormattingRunProperties SetCultureInfo(CultureInfo cultureInfo) {
			if (cultureInfo is null)
				throw new ArgumentNullException(nameof(cultureInfo));
			return new TextFormattingRunProperties(this) { cultureInfo = cultureInfo };
		}

		/// <summary>
		/// Returns a copy with the foreground opacity set
		/// </summary>
		/// <param name="opacity">Opacity, 0 to 1</param>
		/// <returns></returns>
		public TextFormattingRunProperties SetForegroundOpacity(double opacity) =>
			new TextFormattingRunProperties(this) { foregroundOpacity = CheckOpacity(opacity, nameof(opacity)) };

		/// <summary>
		/// Returns a copy with the background opacity set
		/// </summary>
		/// <param name="opacity">Opacity, 0 to 1</param>
		/// <returns></returns>
		public TextFormattingRunProperties SetBackgroundOpacity(double opacity) =>
			new TextFormattingRunProperties(this) { backgroundOpacity = CheckOpacity(opacity, nameof(opacity)) };

		/// <summary>
		/// Returns a copy with the bold flag set
		/// </summary>
		/// <param name="isBold">true if bold</param>
		/// <returns></returns>
		public TextFormattingRunProperties SetBold(bool isBold) =>
			new TextFormattingRunProperties(this) { bold = isBold };

		/// <summary>
		/// Returns a copy with the italic flag set
		/// </summary>
		/// <param name="isItalic">true if italic</param>
		/// <returns></returns>
		public TextFormattingRunProperties SetItalic(bool isItalic) =>
			new TextFormattingRunProperties(this) { italic = isItalic };

		/// <summary>Returns a copy with the foreground brush empty</summary>
		/// <returns></returns>
		public TextFormattingRunProperties ClearForegroundBrush() => new TextFormattingRunProperties(this) { foregroundBrush = null };
		/// <summary>Returns a copy with the background brush empty</summary>
		/// <returns></returns>
		public TextFormattingRunProperties ClearBackgroundBrush() => new TextFormattingRunProperties(this) { backgroundBrush = null };
		/// <summary>Returns a copy with the typeface empty</summary>
		/// <returns></returns>
		public TextFormattingRunProperties ClearTypeface() => new TextFormattingRunProperties(this) { typeface = null };
		/// <summary>Returns a copy with the font rendering em size empty</summary>
		/// <returns></returns>
		public TextFormattingRunProperties ClearFontRenderingEmSize() => new TextFormattingRunProperties(this) { fontRenderingEmSize = null };
		/// <summary>Returns a copy with the font hinting em size empty</summary>
		/// <returns></returns>
		public TextFormattingRunProperties ClearFontHintingEmSize() => new TextFormattingRunProperties(this) { fontHintingEmSize = null };
		/// <summary>Returns a copy with the text decorations empty</summary>
		/// <returns></returns>
		public TextFormattingRunProperties ClearTextDecorations() => new TextFormattingRunProperties(this) { textDecorations = null };
		/// <summary>Returns a copy with the culture empty</summary>
		/// <returns></returns>
		public TextFormattingRunProperties ClearCultureInfo() => new TextFormattingRunProperties(this) { cultureInfo = null };
		/// <summary>Returns a copy with the foreground opacity empty</summary>
		/// <returns></returns>
		public TextFormattingRunProperties ClearForegroundOpacity() => new TextFormattingRunProperties(this) { foregroundOpacity = null };
		/// <summary>Returns a copy with the background opacity empty</summary>
		/// <returns></returns>
		public TextFormattingRunProperties ClearBackgroundOpacity() => new TextFormattingRunProperties(this) { backgroundOpacity = null };
		/// <summary>Returns a copy with the bold flag empty</summary>
		/// <returns></returns>
		public TextFormattingRunProperties ClearBold() => new TextFormattingRunProperties(this) { bold = null };
		/// <summary>Returns a copy with the italic flag empty</summary>
		/// <returns></returns>
		public TextFormattingRunProperties ClearItalic() => new TextFormattingRunProperties(this) { italic = null };

		/// <summary>
		/// Checks whether <paramref name="brush"/> draws like the foreground brush: the brush is empty and
		/// <paramref name="brush"/> is null, or they're equal once immutable (solid color brushes with the same color,
		/// opacity and transforms; other brushes are usually only equal to themselves)
		/// </summary>
		/// <param name="brush">Brush or null</param>
		/// <returns></returns>
		public bool ForegroundBrushSame(IBrush brush) => BrushesEqual(foregroundBrush, brush);

		/// <summary>
		/// Checks whether <paramref name="brush"/> draws like the background brush: the brush is empty and
		/// <paramref name="brush"/> is null, or they're equal once immutable (solid color brushes with the same color,
		/// opacity and transforms; other brushes are usually only equal to themselves)
		/// </summary>
		/// <param name="brush">Brush or null</param>
		/// <returns></returns>
		public bool BackgroundBrushSame(IBrush brush) => BrushesEqual(backgroundBrush, brush);

		static bool BrushesEqual(IBrush stored, IBrush brush) {
			if (stored is null || brush is null)
				return stored is null && brush is null;
			return stored.Equals(brush.ToImmutable());
		}

		/// <summary>
		/// Checks whether <paramref name="other"/> has the same font rendering and hinting em sizes, so text has the same size
		/// </summary>
		/// <param name="other">Other properties</param>
		/// <returns></returns>
		public bool SameSize(TextFormattingRunProperties other) {
			if (other is null)
				throw new ArgumentNullException(nameof(other));
			return FontRenderingEmSize == other.FontRenderingEmSize && FontHintingEmSize == other.FontHintingEmSize;
		}

		/// <summary>
		/// Value equality over every property, including whether it's set
		/// </summary>
		/// <param name="other">Other properties</param>
		/// <returns></returns>
		public bool Equals(TextFormattingRunProperties other) {
			if (other is null)
				return false;
			if (ReferenceEquals(this, other))
				return true;
			return Equals(foregroundBrush, other.foregroundBrush) &&
				Equals(backgroundBrush, other.backgroundBrush) &&
				Nullable.Equals(typeface, other.typeface) &&
				fontRenderingEmSize == other.fontRenderingEmSize &&
				fontHintingEmSize == other.fontHintingEmSize &&
				Equals(textDecorations, other.textDecorations) &&
				Equals(cultureInfo, other.cultureInfo) &&
				foregroundOpacity == other.foregroundOpacity &&
				backgroundOpacity == other.backgroundOpacity &&
				bold == other.bold &&
				italic == other.italic;
		}

		/// <summary>
		/// Value equality with other <see cref="TextFormattingRunProperties"/>; never equal to other <see cref="TextRunProperties"/>.
		/// <see cref="TextRunProperties"/>' <c>Equals(TextRunProperties)</c> isn't virtual: this one hides it and implements
		/// <see cref="IEquatable{T}"/> again, so calls through the base type and through <see cref="IEquatable{T}"/> use it too.
		/// </summary>
		/// <param name="other">Other properties</param>
		/// <returns></returns>
		public new bool Equals(TextRunProperties other) => Equals(other as TextFormattingRunProperties);

		/// <summary>
		/// Value equality with other <see cref="TextFormattingRunProperties"/>
		/// </summary>
		/// <param name="obj">Other object</param>
		/// <returns></returns>
		public override bool Equals(object obj) => Equals(obj as TextFormattingRunProperties);

		/// <summary>
		/// Gets the hash code
		/// </summary>
		/// <returns></returns>
		public override int GetHashCode() {
			var hash = new HashCode();
			hash.Add(foregroundBrush);
			hash.Add(backgroundBrush);
			hash.Add(typeface);
			hash.Add(fontRenderingEmSize);
			hash.Add(fontHintingEmSize);
			hash.Add(textDecorations);
			hash.Add(cultureInfo);
			hash.Add(foregroundOpacity);
			hash.Add(backgroundOpacity);
			hash.Add(bold);
			hash.Add(italic);
			return hash.ToHashCode();
		}
	}
}
