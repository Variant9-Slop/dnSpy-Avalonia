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
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Formatting {
	sealed class FormattedLineSource : IFormattedLineSource {
		public ITextSnapshot SourceTextSnapshot { get; }
		public ITextSnapshot TopTextSnapshot { get; }
		public bool UseDisplayMode { get; }
		public int TabSize { get; }
		public double BaseIndentation { get; }
		public double WordWrapWidth { get; }
		public double MaxAutoIndent { get; }
		public double ColumnWidth { get; }
		public double LineHeight { get; }
		public double TextHeightAboveBaseline { get; }
		public double TextHeightBelowBaseline { get; }
		public ITextAndAdornmentSequencer TextAndAdornmentSequencer { get; }
		public TextRunProperties DefaultTextProperties => classificationFormatMap.DefaultTextProperties;

		readonly ITextParagraphPropertiesFactoryService? textParagraphPropertiesFactoryService;
		readonly IClassifier aggregateClassifier;
		readonly IClassificationFormatMap classificationFormatMap;
		readonly FormattedTextCache formattedTextCache;
		readonly TextFormatter textFormatter;
		readonly TextParagraphProperties defaultTextParagraphProperties;
		readonly double wrapGlyphWidth;

		// Should be enough...
		const int MAX_LINE_LENGTH = 5000;

		public FormattedLineSource(ITextFormatterProvider textFormatterProvider, ITextParagraphPropertiesFactoryService? textParagraphPropertiesFactoryService, ITextSnapshot sourceTextSnapshot, ITextSnapshot visualBufferSnapshot, int tabSize, double baseIndent, double wordWrapWidth, double maxAutoIndent, bool useDisplayMode, IClassifier aggregateClassifier, ITextAndAdornmentSequencer sequencer, IClassificationFormatMap classificationFormatMap, bool isViewWrapEnabled) {
			if (textFormatterProvider is null)
				throw new ArgumentNullException(nameof(textFormatterProvider));
			if (sourceTextSnapshot is null)
				throw new ArgumentNullException(nameof(sourceTextSnapshot));
			if (visualBufferSnapshot is null)
				throw new ArgumentNullException(nameof(visualBufferSnapshot));
			if (classificationFormatMap is null)
				throw new ArgumentNullException(nameof(classificationFormatMap));
			if (tabSize <= 0)
				throw new ArgumentOutOfRangeException(nameof(tabSize));
			if (sourceTextSnapshot != visualBufferSnapshot)
				throw new NotSupportedException("Text snapshot must be identical to visual snapshot");

			textFormatter = textFormatterProvider.Create(useDisplayMode);
			formattedTextCache = new FormattedTextCache(useDisplayMode);
			this.textParagraphPropertiesFactoryService = textParagraphPropertiesFactoryService;
			SourceTextSnapshot = sourceTextSnapshot;
			TopTextSnapshot = visualBufferSnapshot;
			UseDisplayMode = useDisplayMode;
			TabSize = tabSize;
			BaseIndentation = baseIndent;
			WordWrapWidth = wordWrapWidth;
			MaxAutoIndent = Math.Round(maxAutoIndent);
			ColumnWidth = formattedTextCache.GetColumnWidth(classificationFormatMap.DefaultTextProperties);
			wrapGlyphWidth = isViewWrapEnabled ? 1.5 * ColumnWidth : 0;
			LineHeight = WpfTextViewLine.DEFAULT_TOP_SPACE + WpfTextViewLine.DEFAULT_BOTTOM_SPACE + formattedTextCache.GetLineHeight(classificationFormatMap.DefaultTextProperties);
			TextHeightAboveBaseline = formattedTextCache.GetTextHeightAboveBaseline(classificationFormatMap.DefaultTextProperties);
			TextHeightBelowBaseline = formattedTextCache.GetTextHeightBelowBaseline(classificationFormatMap.DefaultTextProperties);
			TextAndAdornmentSequencer = sequencer ?? throw new ArgumentNullException(nameof(sequencer));
			this.aggregateClassifier = aggregateClassifier ?? throw new ArgumentNullException(nameof(aggregateClassifier));
			this.classificationFormatMap = classificationFormatMap;
			defaultTextParagraphProperties = new TextFormattingParagraphProperties(classificationFormatMap.DefaultTextProperties, ColumnWidth * TabSize);
		}

		ITextSnapshotLine GetBufferLine(ITextAndAdornmentCollection coll) =>
			coll[0].Span.GetSpans(SourceTextSnapshot)[0].Start.GetContainingLine();

		public Collection<IFormattedLine> FormatLineInVisualBuffer(ITextSnapshotLine visualLine) {
			if (visualLine is null)
				throw new ArgumentNullException(nameof(visualLine));
			if (visualLine.Snapshot != TopTextSnapshot)
				throw new ArgumentException();

			var seqColl = TextAndAdornmentSequencer.CreateTextAndAdornmentCollection(visualLine, visualLine.Snapshot);
			var bufferLine = GetBufferLine(seqColl);
			var linePartsCollection = CreateLinePartsCollection(seqColl, bufferLine.ExtentIncludingLineBreak);
			var textSource = new LinePartsTextSource(linePartsCollection);
			var lines = new Collection<IFormattedLine>();

			double autoIndent = BaseIndentation;
			int column = 0;
			int linePartsIndex = 0;
			var lineParts = linePartsCollection.LineParts;
			for (int lineSegment = 0; ; lineSegment++) {
				var paragraphProperties = textParagraphPropertiesFactoryService?.Create(this,
					classificationFormatMap.DefaultTextProperties,
					TextAndAdornmentSequencer.BufferGraph.CreateMappingSpan(bufferLine.Extent, SpanTrackingMode.EdgeNegative),
					TextAndAdornmentSequencer.BufferGraph.CreateMappingPoint(textSource.ConvertColumnToBufferPosition(column), PointTrackingMode.Negative), lineSegment)
					?? defaultTextParagraphProperties;

				var textLine = WordWrapWidth == 0 ?
					FormatLine(textSource, column, column + MAX_LINE_LENGTH, double.PositiveInfinity, paragraphProperties) :
					FormatWrappedLine(textSource, column, linePartsIndex, Math.Max(1, WordWrapWidth - autoIndent - wrapGlyphWidth), paragraphProperties);

				int startColumn = column;
				int length = textLine.GetLength(textSource.EndOfLine);
				column += length;

				int linePartsEnd = linePartsIndex;
				Debug.Assert(lineParts.Count == 0 || linePartsEnd < lineParts.Count);
				while (linePartsEnd < lineParts.Count) {
					var part = lineParts[linePartsEnd];
					linePartsEnd++;
					if (column <= part.Column + part.ColumnLength)
						break;
				}
				linePartsEnd--;

				var startPos = textSource.ConvertColumnToBufferPosition(startColumn);
				var endPos = textSource.ConvertColumnToBufferPosition(column);
				if (column >= textSource.Length) {
					endPos = bufferLine.ExtentIncludingLineBreak.End;
					linePartsEnd = lineParts.Count - 1;
				}

				var lineSpan = new SnapshotSpan(startPos, endPos);
				var wpfLine = new WpfTextViewLine(TextAndAdornmentSequencer.BufferGraph, linePartsCollection, linePartsIndex, linePartsEnd - linePartsIndex + 1, startColumn, column, bufferLine, lineSpan, visualLine.Snapshot, textLine, autoIndent, ColumnWidth);
				lines.Add(wpfLine);

				if (column >= textSource.Length) {
					Debug.Assert(column == textSource.Length);
					break;
				}
				if (startColumn == column)
					throw new InvalidOperationException();

				linePartsIndex = linePartsEnd;
				while (linePartsIndex < lineParts.Count) {
					var part = lineParts[linePartsIndex];
					if (column < part.Column + part.ColumnLength)
						break;
					linePartsIndex++;
				}

				if (lineSegment == 0) {
					autoIndent = 0;
					var firstCharColumn = textSource.GetColumnOfFirstNonWhitespace();
					if (firstCharColumn < column)
						autoIndent += textLine.GetDistanceFromCharacterHit(new CharacterHit(firstCharColumn, 0));
					autoIndent += TabSize / 2 * ColumnWidth;
					if (autoIndent > MaxAutoIndent)
						autoIndent = MaxAutoIndent;
					// Base indentation should always be included
					autoIndent += BaseIndentation;
				}
			}

			return lines;
		}

		// Formats the text up to maxEndColumn, or less if it doesn't fit. An infinite width doesn't wrap (a width of 0 would wrap
		// at every opportunity).
		TextLine FormatLine(LinePartsTextSource textSource, int column, int maxEndColumn, double width, TextParagraphProperties paragraphProperties) {
			textSource.SetEndColumn(maxEndColumn);
			// Never null: the text source always returns at least an end-of-line run
			return textFormatter.FormatLine(textSource, column, width, paragraphProperties)!;
		}

		TextLine FormatWrappedLine(LinePartsTextSource textSource, int column, int linePartsIndex, double width, TextParagraphProperties paragraphProperties) {
			// The formatter reads all text it can get, so it only gets a bit more than what fits in a row, or more if that isn't enough
			for (int maxLength = (int)Math.Min(MAX_LINE_LENGTH, width / ColumnWidth + 32); ; maxLength = Math.Min(MAX_LINE_LENGTH, maxLength * 2)) {
				int maxEndColumn = column + maxLength;
				// The formatter can wrap inside whitespace if it's at the end of the text
				int index = linePartsIndex;
				while (char.IsWhiteSpace(textSource.GetCharacter(maxEndColumn - 1, ref index)))
					maxEndColumn++;

				var textLine = FormatLine(textSource, column, maxEndColumn, width, paragraphProperties);
				int endColumn = column + textLine.GetLength(textSource.EndOfLine);
				if (endColumn >= textSource.Length)
					return textLine;
				if (endColumn != maxEndColumn || maxLength == MAX_LINE_LENGTH) {
					int wrapColumn = GetWrapColumn(textSource, column, endColumn, linePartsIndex, width - textLine.WidthIncludingTrailingWhitespace, paragraphProperties);
					if (wrapColumn == endColumn)
						return textLine;
					textLine.Dispose();
					return FormatLine(textSource, column, wrapColumn, double.PositiveInfinity, paragraphProperties);
				}
				textLine.Dispose();
			}
		}

		// Gets the column where the row wraps, which is the formatter's (endColumn) or one of WordWrapUtilities' opportunities
		int GetWrapColumn(LinePartsTextSource textSource, int startColumn, int endColumn, int linePartsIndex, double remainingWidth, TextParagraphProperties paragraphProperties) {
			int wrapColumn = startColumn;
			char prev = '\0';
			char next = textSource.GetCharacter(startColumn, ref linePartsIndex);
			for (int column = startColumn + 1; column <= endColumn; column++) {
				prev = next;
				next = textSource.GetCharacter(column, ref linePartsIndex);
				if (WordWrapUtilities.CanWrapBetween(prev, next))
					wrapColumn = column;
			}
			// The formatter splits a word only if it found no other place to wrap the row
			if (!WordWrapUtilities.CanFormatterWrapBetween(prev, next))
				return wrapColumn == startColumn ? endColumn : wrapColumn;

			wrapColumn = endColumn;
			// There can be more than one character per column if the font is proportional
			int maxEndColumn = (int)Math.Min(textSource.Length, endColumn + 2 * remainingWidth / ColumnWidth);
			TextLine? remainingLine = null;
			for (int column = endColumn + 1; column < maxEndColumn; column++) {
				prev = next;
				next = textSource.GetCharacter(column, ref linePartsIndex);
				if (WordWrapUtilities.CanWrapBetween(prev, next)) {
					remainingLine ??= FormatLine(textSource, endColumn, maxEndColumn, double.PositiveInfinity, paragraphProperties);
					// Text that fits exactly can be a bit wider because of rounding errors
					if (remainingLine.GetDistanceFromCharacterHit(new CharacterHit(column)) > remainingWidth + 0.01)
						break;
					wrapColumn = column;
				}
			}
			remainingLine?.Dispose();
			return wrapColumn;
		}

		LinePartsCollection CreateLinePartsCollection(ITextAndAdornmentCollection coll, SnapshotSpan lineExtent) {
			if (coll.Count == 0)
				return new LinePartsCollection(emptyLineParts, lineExtent);

			var list = new List<LinePart>();

			int column = 0;
			int startOffs = lineExtent.Start.Position;
			foreach (var seqElem in coll) {
				var seqSpans = seqElem.Span.GetSpans(SourceTextSnapshot);
				if (seqElem.ShouldRenderText) {
					foreach (var span in seqSpans) {
						var cspans = aggregateClassifier.GetClassificationSpans(span);
						int lastOffs = span.Start.Position;
						for (int i = 0; i < cspans.Count; i++) {
							var cspan = cspans[i];
							int otherSize = cspan.Span.Start.Position - lastOffs;
							if (otherSize != 0) {
								Debug.Assert(otherSize > 0);
								list.Add(new LinePart(list.Count, column, new Span(lastOffs - startOffs, otherSize), DefaultTextProperties));
								column += otherSize;
							}
							Add(list, column, cspan, lineExtent);
							column += cspan.Span.Length;
							lastOffs = cspan.Span.End.Position;
						}
						int lastSize = span.End.Position - lastOffs;
						if (lastSize != 0) {
							list.Add(new LinePart(list.Count, column, new Span(lastOffs - startOffs, lastSize), DefaultTextProperties));
							column += lastSize;
						}
					}
				}
				else {
					if (seqElem is IAdornmentElement adornmentElement && seqSpans.Count == 1) {
						var span = seqSpans[0].Span;
						list.Add(new LinePart(list.Count, column, new Span(span.Start - startOffs, span.Length), adornmentElement, DefaultTextProperties));
						column += list[list.Count - 1].ColumnLength;
					}
				}
			}
			Debug.Assert(list.Sum(a => a.ColumnLength) == column);

			return new LinePartsCollection(list, lineExtent);
		}
		static readonly List<LinePart> emptyLineParts = new List<LinePart>();

		void Add(List<LinePart> list, int column, ClassificationSpan cspan, SnapshotSpan lineExtent) {
			if (cspan.Span.Length == 0)
				return;
			int startOffs = lineExtent.Start.Position;
			var props = classificationFormatMap.GetTextProperties(cspan.ClassificationType);
			if (list.Count > 0) {
				var last = list[list.Count - 1];
				if (last.AdornmentElement is null && ReferenceEquals(last.TextRunProperties, props) && last.Span.End == cspan.Span.Start) {
					list[list.Count - 1] = new LinePart(list.Count - 1, last.Column, Span.FromBounds(last.Span.Start - startOffs, cspan.Span.End - startOffs), last.TextRunProperties!);
					return;
				}
			}
			list.Add(new LinePart(list.Count, column, new Span(cspan.Span.Span.Start - startOffs, cspan.Span.Span.Length), props));
		}
	}
}
