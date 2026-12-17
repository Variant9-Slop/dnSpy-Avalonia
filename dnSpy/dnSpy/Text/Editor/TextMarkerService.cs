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
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Threading;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text.WPF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor {
	[Export(typeof(ITextMarkerProviderFactory))]
	sealed class TextMarkerProviderFactory : ITextMarkerProviderFactory {
		public SimpleTagger<TextMarkerTag> GetTextMarkerTagger(ITextBuffer textBuffer) {
			if (textBuffer is null)
				throw new ArgumentNullException(nameof(textBuffer));
			return textBuffer.Properties.GetOrCreateSingletonProperty(() => new SimpleTagger<TextMarkerTag>(textBuffer));
		}
	}

	[Export(typeof(ITaggerProvider))]
	[ContentType(ContentTypes.Text)]
	[TextViewRole(PredefinedTextViewRoles.Analyzable)]
	[TextViewRole(PredefinedTextViewRoles.Interactive)]
	[TagType(typeof(TextMarkerTag))]
	sealed class TextMarkerServiceTaggerProvider : ITaggerProvider {
		readonly ITextMarkerProviderFactory textMarkerProviderFactory;

		[ImportingConstructor]
		TextMarkerServiceTaggerProvider(ITextMarkerProviderFactory textMarkerProviderFactory) => this.textMarkerProviderFactory = textMarkerProviderFactory;

		public ITagger<T>? CreateTagger<T>(ITextBuffer buffer) where T : ITag {
			if (buffer is null)
				throw new ArgumentNullException(nameof(buffer));
			return textMarkerProviderFactory.GetTextMarkerTagger(buffer) as ITagger<T>;
		}
	}

	[Export(typeof(IAvaloniaTextViewCreationListener))]
	[ContentType(ContentTypes.Text)]
	[TextViewRole(PredefinedTextViewRoles.Analyzable)]
	[TextViewRole(PredefinedTextViewRoles.Interactive)]
	sealed class TextMarkerServiceWpfTextViewCreationListener : IAvaloniaTextViewCreationListener {
		readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;
		readonly IEditorFormatMapService editorFormatMapService;

		[ImportingConstructor]
		TextMarkerServiceWpfTextViewCreationListener(IViewTagAggregatorFactoryService viewTagAggregatorFactoryService, IEditorFormatMapService editorFormatMapService) {
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
			this.editorFormatMapService = editorFormatMapService;
		}

		public void TextViewCreated(IAvaloniaTextView textView) =>
			new TextMarkerService(textView, viewTagAggregatorFactoryService.CreateTagAggregator<ITextMarkerTag>(textView), editorFormatMapService.GetEditorFormatMap(textView));
	}

	sealed class TextMarkerService {
#pragma warning disable CS0169
		[Export(typeof(AdornmentLayerDefinition))]
		[Name(PredefinedDsAdornmentLayers.NegativeTextMarkerLayer)]
		[Order(After = PredefinedDsAdornmentLayers.BottomLayer, Before = PredefinedDsAdornmentLayers.TopLayer)]
		[Order(Before = PredefinedDsAdornmentLayers.GlyphTextMarker, After = PredefinedAdornmentLayers.Outlining)]
		[Order(Before = PredefinedAdornmentLayers.TextMarker)]
		[Order(Before = PredefinedAdornmentLayers.CurrentLineHighlighter)]
		static AdornmentLayerDefinition? negativeTextMarkerAdornmentLayerDefinition;

		[Export(typeof(AdornmentLayerDefinition))]
		[Name(PredefinedAdornmentLayers.TextMarker)]
		[Order(After = PredefinedDsAdornmentLayers.BottomLayer, Before = PredefinedDsAdornmentLayers.TopLayer)]
		[Order(Before = PredefinedAdornmentLayers.Selection, After = PredefinedAdornmentLayers.Outlining)]
		static AdornmentLayerDefinition? textMarkerAdornmentLayerDefinition;
#pragma warning restore CS0169

		readonly IAvaloniaTextView wpfTextView;
		readonly ITagAggregator<ITextMarkerTag> tagAggregator;
		readonly IEditorFormatMap editorFormatMap;
		readonly IAdornmentLayer textMarkerAdornmentLayer;
		readonly IAdornmentLayer negativeTextMarkerAdornmentLayer;
		readonly List<MarkerElement> markerElements;
		bool useReducedOpacityForHighContrast;
		bool isInContrastMode;

		public TextMarkerService(IAvaloniaTextView wpfTextView, ITagAggregator<ITextMarkerTag> tagAggregator, IEditorFormatMap editorFormatMap) {
			this.wpfTextView = wpfTextView ?? throw new ArgumentNullException(nameof(wpfTextView));
			this.tagAggregator = tagAggregator ?? throw new ArgumentNullException(nameof(tagAggregator));
			this.editorFormatMap = editorFormatMap ?? throw new ArgumentNullException(nameof(editorFormatMap));
			textMarkerAdornmentLayer = wpfTextView.GetAdornmentLayer(PredefinedAdornmentLayers.TextMarker);
			negativeTextMarkerAdornmentLayer = wpfTextView.GetAdornmentLayer(PredefinedDsAdornmentLayers.NegativeTextMarkerLayer);
			markerElements = new List<MarkerElement>();
			useReducedOpacityForHighContrast = wpfTextView.Options.GetOptionValue(DefaultAvaloniaViewOptions.UseReducedOpacityForHighContrastOptionId);
			isInContrastMode = wpfTextView.Options.IsInContrastMode();
			onRemovedDelegate = OnRemoved;
			wpfTextView.Closed += WpfTextView_Closed;
			wpfTextView.LayoutChanged += WpfTextView_LayoutChanged;
			wpfTextView.Options.OptionChanged += Options_OptionChanged;
			tagAggregator.BatchedTagsChanged += TagAggregator_BatchedTagsChanged;
			editorFormatMap.FormatMappingChanged += EditorFormatMap_FormatMappingChanged;
		}

		void Options_OptionChanged(object? sender, EditorOptionChangedEventArgs e) {
			if (e.OptionId == DefaultAvaloniaViewOptions.UseReducedOpacityForHighContrastOptionName) {
				bool old = ShouldUseHighContrastOpacity;
				useReducedOpacityForHighContrast = wpfTextView.Options.GetOptionValue(DefaultAvaloniaViewOptions.UseReducedOpacityForHighContrastOptionId);
				if (old != ShouldUseHighContrastOpacity)
					RefreshExistingMarkers();
			}
			else if (e.OptionId == DefaultTextViewHostOptions.IsInContrastModeName) {
				bool old = ShouldUseHighContrastOpacity;
				isInContrastMode = wpfTextView.Options.IsInContrastMode();
				if (old != ShouldUseHighContrastOpacity)
					RefreshExistingMarkers();
			}
		}

		sealed class MarkerElement : Control {
			readonly Geometry geometry;

			public IBrush? BackgroundBrush {
				get => backgroundBrush;
				set {
					if (value is null)
						throw new ArgumentNullException(nameof(value));
					if (!BrushComparer.Equals(value, backgroundBrush)) {
						backgroundBrush = value;
						InvalidateVisual();
					}
				}
			}
			IBrush? backgroundBrush;

			public IPen? Pen {
				get => pen;
				set {
					if (pen != value) {
						pen = value;
						InvalidateVisual();
					}
				}
			}
			IPen? pen;

			public SnapshotSpan Span { get; private set; }
			public string Type { get; }
			public new int ZIndex { get; }

			public MarkerElement(SnapshotSpan span, string type, int zIndex, Geometry geometry) {
				if (span.Snapshot is null)
					throw new ArgumentException();
				Span = span;
				Type = type ?? throw new ArgumentNullException(nameof(type));
				ZIndex = zIndex;
				this.geometry = geometry ?? throw new ArgumentNullException(nameof(geometry));
				base.ZIndex = zIndex;
			}

			public void AdvanceSnapshot(ITextSnapshot snapshot) =>
				Span = Span.TranslateTo(snapshot, SpanTrackingMode.EdgeExclusive);

			public override void Render(DrawingContext drawingContext) {
				base.Render(drawingContext);
				drawingContext.DrawGeometry(BackgroundBrush, Pen, geometry);
			}
		}

		void EditorFormatMap_FormatMappingChanged(object? sender, FormatItemsEventArgs e) {
			if (markerElements.Count == 0)
				return;

			bool refresh = false;
			if (e.ChangedItems.Count > 50)
				refresh = true;
			if (!refresh) {
				var hash = new HashSet<string>(StringComparer.Ordinal);
				foreach (var elem in markerElements)
					hash.Add(elem.Type);
				foreach (var s in e.ChangedItems) {
					if (hash.Contains(s)) {
						refresh = true;
						break;
					}
				}
			}

			if (refresh)
				RefreshExistingMarkers();
		}

		void RefreshExistingMarkers() {
			foreach (var markerElement in markerElements) {
				var props = editorFormatMap.GetProperties(markerElement.Type);
				markerElement.BackgroundBrush = GetBackgroundBrush(props);
				markerElement.Pen = GetPen(props);
				int zIndex = props[MarkerFormatDefinition.ZOrderId] as int? ?? 0;
				if (markerElement.ZIndex != zIndex) {
					UpdateRange(new NormalizedSnapshotSpanCollection(wpfTextView.TextViewLines.FormattedSpan));
					return;
				}
			}
		}

		void TagAggregator_BatchedTagsChanged(object? sender, BatchedTagsChangedEventArgs e) {
			if (wpfTextView.IsClosed)
				return;
			Dispatcher.UIThread.VerifyAccess();
			List<SnapshotSpan>? intersectionSpans = null;
			foreach (var mappingSpan in e.Spans) {
				foreach (var span in mappingSpan.GetSpans(wpfTextView.TextSnapshot)) {
					var intersection = wpfTextView.TextViewLines.FormattedSpan.Intersection(span);
					if (intersection is not null) {
						if (intersectionSpans is null)
							intersectionSpans = new List<SnapshotSpan>();
						intersectionSpans.Add(intersection.Value);
					}
				}
			}
			if (intersectionSpans is not null)
				UpdateRange(new NormalizedSnapshotSpanCollection(intersectionSpans));
		}

		void RemoveMarkerElements(NormalizedSnapshotSpanCollection spans) {
			if (spans.Count == 0)
				return;
			for (int i = markerElements.Count - 1; i >= 0; i--) {
				var markerElement = markerElements[i];
				if (spans.IntersectsWith(markerElement.Span)) {
					var layer = markerElement.ZIndex < 0 ? negativeTextMarkerAdornmentLayer : textMarkerAdornmentLayer;
					layer.RemoveAdornment(markerElement);
				}
			}
		}

		void AddMarkerElements(NormalizedSnapshotSpanCollection spans) {
			foreach (var tag in tagAggregator.GetTags(spans)) {
				if (tag.Tag?.Type is null)
					continue;
				foreach (var span in tag.Span.GetSpans(wpfTextView.TextSnapshot)) {
					if (!span.IntersectsWith(wpfTextView.TextViewLines.FormattedSpan))
						continue;
					var markerElement = TryCreateMarkerElement(span, tag.Tag);
					if (markerElement is null)
						continue;
					var layer = markerElement.ZIndex < 0 ? negativeTextMarkerAdornmentLayer : textMarkerAdornmentLayer;
					bool added = layer.AddAdornment(AdornmentPositioningBehavior.TextRelative, markerElement.Span, null, markerElement, onRemovedDelegate);
					if (added)
						markerElements.Add(markerElement);
				}
			}
		}

		readonly AdornmentRemovedCallback onRemovedDelegate;
		void OnRemoved(object tag, Control element) => markerElements.Remove((MarkerElement)element);

		void UpdateRange(NormalizedSnapshotSpanCollection spans) {
			if (spans.Count == 1 && spans[0].Start.Position == 0 && spans[0].Length == spans[0].Snapshot.Length)
				RemoveAllMarkerElements();
			else
				RemoveMarkerElements(spans);
			AddMarkerElements(spans);
		}

		void RemoveAllMarkerElements() {
			// Clear this first so the remove-callback won't try to remove anything from this list (it'll be empty!)
			markerElements.Clear();
			negativeTextMarkerAdornmentLayer.RemoveAllAdornments();
			textMarkerAdornmentLayer.RemoveAllAdornments();
		}

		bool ShouldUseHighContrastOpacity => useReducedOpacityForHighContrast && isInContrastMode;

		IBrush GetBackgroundBrush(ResourceDictionary props) {
			const double BG_BRUSH_OPACITY = 0.8;
			const double BG_BRUSH_HIGHCONTRAST_OPACITY = 0.5;
			IBrush newBrush;
			if (props[EditorFormatDefinition.BackgroundColorId] is Color color)
				newBrush = new ImmutableSolidColorBrush(color, BG_BRUSH_OPACITY);
			else if (props[EditorFormatDefinition.BackgroundBrushId] is ISolidColorBrush scBrush)
				newBrush = new ImmutableSolidColorBrush(scBrush.Color, BG_BRUSH_OPACITY);
			else if (props[MarkerFormatDefinition.FillId] is IBrush fillBrush)
				newBrush = fillBrush.ToImmutable();
			else
				newBrush = new ImmutableSolidColorBrush(Colors.DarkGray, BG_BRUSH_OPACITY);

			// Only solid colour brushes can get another opacity
			if (ShouldUseHighContrastOpacity && newBrush is ISolidColorBrush solidBrush)
				newBrush = new ImmutableSolidColorBrush(solidBrush.Color, BG_BRUSH_HIGHCONTRAST_OPACITY);

			return newBrush;
		}

		IPen? GetPen(ResourceDictionary props) {
			const double PEN_THICKNESS = 0.5;
			IPen? newPen;
			if (props[EditorFormatDefinition.ForegroundColorId] is Color color)
				newPen = new ImmutablePen(new ImmutableSolidColorBrush(color), PEN_THICKNESS);
			else if (props[EditorFormatDefinition.ForegroundBrushId] is ISolidColorBrush scBrush)
				newPen = new ImmutablePen(scBrush.ToImmutable(), PEN_THICKNESS);
			else if ((newPen = props[MarkerFormatDefinition.BorderId] as IPen) is Pen pen)
				newPen = pen.ToImmutable();

			return newPen;
		}

		MarkerElement? TryCreateMarkerElement(SnapshotSpan span, ITextMarkerTag tag) {
			Debug2.Assert(tag.Type is not null);
			var geo = wpfTextView.TextViewLines.GetMarkerGeometry(span);
			if (geo is null)
				return null;

			var type = tag.Type ?? string.Empty;
			var props = editorFormatMap.GetProperties(type);
			int zIndex = props[MarkerFormatDefinition.ZOrderId] as int? ?? 0;
			var markerElement = new MarkerElement(span, type, zIndex, geo);
			markerElement.BackgroundBrush = GetBackgroundBrush(props);
			markerElement.Pen = GetPen(props);
			return markerElement;
		}

		void WpfTextView_LayoutChanged(object? sender, TextViewLayoutChangedEventArgs e) => UpdateLines(e.NewOrReformattedLines, e.OldSnapshot, e.NewSnapshot);
		void UpdateLines(IList<ITextViewLine> newOrReformattedLines, ITextSnapshot oldSnapshot, ITextSnapshot newSnapshot) {
			if (newOrReformattedLines.Count == wpfTextView.TextViewLines.Count)
				RemoveAllMarkerElements();

			if (oldSnapshot != newSnapshot) {
				foreach (var markerElement in markerElements)
					markerElement.AdvanceSnapshot(newSnapshot);
			}
			Debug.Assert(markerElements.Count == 0 || markerElements[0].Span.Snapshot == newSnapshot);

			var lineSpans = new List<SnapshotSpan>();
			foreach (var line in newOrReformattedLines)
				lineSpans.Add(line.ExtentIncludingLineBreak);
			var spans = new NormalizedSnapshotSpanCollection(lineSpans);
			UpdateRange(spans);
		}

		void WpfTextView_Closed(object? sender, EventArgs e) {
			RemoveAllMarkerElements();
			wpfTextView.Closed -= WpfTextView_Closed;
			wpfTextView.LayoutChanged -= WpfTextView_LayoutChanged;
			wpfTextView.Options.OptionChanged -= Options_OptionChanged;
			tagAggregator.BatchedTagsChanged -= TagAggregator_BatchedTagsChanged;
			editorFormatMap.FormatMappingChanged -= EditorFormatMap_FormatMappingChanged;
		}
	}
}
