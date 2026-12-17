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
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Threading;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using CTC = dnSpy.Contracts.Text.Classification;
using TE = dnSpy.Text.Editor;
using VSTC = Microsoft.VisualStudio.Text.Classification;
using VSTE = Microsoft.VisualStudio.Text.Editor;
using VSTF = Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Editor {
	sealed class HexCaretLayer : Control {
		const double INACTIVE_CARET_HEIGHT = 2.0;

		public HexColumnType ActiveColumn {
			get => activeColumn;
			set {
				if (value != HexColumnType.Values && value != HexColumnType.Ascii)
					throw new ArgumentOutOfRangeException(nameof(value));
				if (activeColumn != value) {
					activeColumn = value;
					UpdateCaretProperties();
				}
			}
		}
		HexColumnType activeColumn;

		public bool IsValuesCaretPresent {
			get => isValuesCaretPresent;
			set {
				if (isValuesCaretPresent != value) {
					isValuesCaretPresent = value;
					UpdateCaretProperties();
				}
			}
		}
		bool isValuesCaretPresent;

		public bool IsAsciiCaretPresent {
			get => isAsciiCaretPresent;
			set {
				if (isAsciiCaretPresent != value) {
					isAsciiCaretPresent = value;
					UpdateCaretProperties();
				}
			}
		}
		bool isAsciiCaretPresent;

		readonly CaretGeometry valuesCaretGeometry;
		readonly CaretGeometry asciiCaretGeometry;

		IBrush? activeCaretBrush;
		IBrush? activeOverwriteCaretBrush;
		IBrush? inactiveCaretBrush;
		IBrush? inactiveOverwriteCaretBrush;

		bool drawCaretShape;
		bool overwriteMode;
		DispatcherTimer? dispatcherTimer;

		public bool OverwriteMode {
			get => overwriteMode;
			set {
				if (overwriteMode != value) {
					overwriteMode = value;
					UpdateCaretProperties();
				}
			}
		}

		public double ValuesTop {
			get {
				if (!drawCaretShape)
					throw new InvalidOperationException();
				return valuesCaretGeometry.Rect.Top;
			}
		}

		public double ValuesHeight {
			get {
				if (!drawCaretShape)
					throw new InvalidOperationException();
				return valuesCaretGeometry.Rect.Height;
			}
		}

		public double ValuesLeft => valuesCaretGeometry.Rect.Left;
		public double ValuesRight => ValuesLeft + ValuesWidth;
		public double ValuesBottom => ValuesTop + ValuesHeight;
		public double ValuesWidth => valuesCaretGeometry.Rect.Width;

		public double AsciiTop {
			get {
				if (!drawCaretShape)
					throw new InvalidOperationException();
				return asciiCaretGeometry.Rect.Top;
			}
		}

		public double AsciiHeight {
			get {
				if (!drawCaretShape)
					throw new InvalidOperationException();
				return asciiCaretGeometry.Rect.Height;
			}
		}

		public double AsciiLeft => asciiCaretGeometry.Rect.Left;
		public double AsciiRight => AsciiLeft + AsciiWidth;
		public double AsciiBottom => AsciiTop + AsciiHeight;
		public double AsciiWidth => asciiCaretGeometry.Rect.Width;

		public bool IsHidden {
			get => isHidden;
			set {
				if (isHidden == value)
					return;
				isHidden = value;
				if (isHidden)
					RemoveAdornment();
				else {
					AddAdornment();
					UpdateCaretProperties();
				}
			}
		}
		bool isHidden;

		readonly HexCaretImpl hexCaret;
		readonly HexAdornmentLayer layer;
		readonly VSTC.IClassificationFormatMap classificationFormatMap;
		readonly VSTC.IClassificationType activeCaretClassificationType;
		readonly VSTC.IClassificationType inactiveCaretClassificationType;
		readonly WpfHexViewImpl? wpfHexViewImpl;

		public HexCaretLayer(HexCaretImpl hexCaret, HexAdornmentLayer layer, VSTC.IClassificationFormatMap classificationFormatMap, VSTC.IClassificationTypeRegistryService classificationTypeRegistryService) {
			if (classificationTypeRegistryService is null)
				throw new ArgumentNullException(nameof(classificationTypeRegistryService));
			overwriteMode = true;
			this.hexCaret = hexCaret ?? throw new ArgumentNullException(nameof(hexCaret));
			this.layer = layer ?? throw new ArgumentNullException(nameof(layer));
			this.classificationFormatMap = classificationFormatMap ?? throw new ArgumentNullException(nameof(classificationFormatMap));
			activeCaretClassificationType = classificationTypeRegistryService.GetClassificationType(CTC.ThemeClassificationTypeNames.HexCaret);
			inactiveCaretClassificationType = classificationTypeRegistryService.GetClassificationType(CTC.ThemeClassificationTypeNames.HexInactiveCaret);
			valuesCaretGeometry = new CaretGeometry();
			asciiCaretGeometry = new CaretGeometry();
			layer.HexView.Selection.SelectionChanged += Selection_SelectionChanged;
			layer.HexView.VisualElement.AddHandler(GotFocusEvent, VisualElement_GotKeyboardFocus, RoutingStrategies.Bubble, true);
			layer.HexView.VisualElement.AddHandler(LostFocusEvent, VisualElement_LostKeyboardFocus, RoutingStrategies.Bubble, true);
			wpfHexViewImpl = layer.HexView as WpfHexViewImpl;
			if (wpfHexViewImpl is not null) {
				wpfHexViewImpl.IsVisibleInWindowChanged += VisualElement_IsVisibleChanged;
				wpfHexViewImpl.IsWindowActiveChanged += HexView_IsWindowActiveChanged;
			}
			classificationFormatMap.ClassificationFormatMappingChanged += ClassificationFormatMap_ClassificationFormatMappingChanged;
			AddAdornment();
		}

		void ClassificationFormatMap_ClassificationFormatMappingChanged(object? sender, EventArgs e) {
			activeCaretBrush = null;
			activeOverwriteCaretBrush = null;
			inactiveCaretBrush = null;
			inactiveOverwriteCaretBrush = null;
			InvalidateVisual();
		}

		bool IsHexViewVisible => wpfHexViewImpl?.IsVisibleInWindow ?? layer.HexView.VisualElement.IsEffectivelyVisible;

		void VisualElement_IsVisibleChanged(object? sender, EventArgs e) {
			if (!IsHexViewVisible)
				StopTimer();
			else
				UpdateCaretProperties();
		}

		bool IsWindowActive => wpfHexViewImpl?.IsWindowActive ?? true;

		// The view keeps its focus in an inactive window: hide the caret as if it had lost the focus
		void HexView_IsWindowActiveChanged(object? sender, EventArgs e) {
			if (IsWindowActive) {
				if (!IsHidden)
					UpdateCaretProperties();
			}
			else {
				layer.Opacity = 0;
				StopTimer();
			}
		}

		void VisualElement_GotKeyboardFocus(object? sender, FocusChangedEventArgs e) {
			if (!IsHidden)
				UpdateCaretProperties();
		}

		void VisualElement_LostKeyboardFocus(object? sender, FocusChangedEventArgs e) {
			layer.Opacity = 0;
			StopTimer();
		}

		void RemoveAdornment() => layer.RemoveAllAdornments();
		void AddAdornment() => layer.AddAdornment(VSTE.AdornmentPositioningBehavior.OwnerControlled, (HexBufferSpan?)null, null, this, null);

		readonly struct SelectionState {
			readonly byte state;

			public SelectionState(HexSelection selection) => state = (byte)(selection.IsEmpty ? 1 : 0);

			public bool Equals(SelectionState other) => state == other.state;
		}

		void Selection_SelectionChanged(object? sender, EventArgs e) {
			if (!new SelectionState(layer.HexView.Selection).Equals(oldSelectionState)) {
				// Delay this because the caret's position hasn't been updated yet.
				Dispatcher.UIThread.Post(UpdateCaretProperties, DispatcherPriority.Normal);
			}
		}
		SelectionState oldSelectionState;

		internal void CaretPositionChanged() => UpdateCaretProperties();
		internal void OnLayoutChanged(HexViewLayoutChangedEventArgs e) => UpdateCaretProperties();

		public void SetImeStarted(bool started) {
			if (imeStarted == started)
				return;
			imeStarted = started;
			UpdateCaretProperties(true);
		}
		bool imeStarted;

		// The input method's composition text, shown at the active caret until it's committed
		public string? PreeditText {
			get => preeditText;
			set {
				if (preeditText == value)
					return;
				preeditText = value;
				if (preeditText is not null && drawCaretShape)
					layer.Opacity = 1;
				InvalidateVisual();
			}
		}
		string? preeditText;

		void UpdateCaretProperties() => UpdateCaretProperties(false);
		void UpdateCaretProperties(bool forceInvalidateVisual) {
			if (inUpdateCaretPropertiesCore)
				Dispatcher.UIThread.Post(() => UpdateCaretProperties(forceInvalidateVisual), DispatcherPriority.Send);
			else {
				inUpdateCaretPropertiesCore = true;
				try {
					UpdateCaretPropertiesCore(forceInvalidateVisual);
				}
				finally {
					inUpdateCaretPropertiesCore = false;
				}
			}
		}
		bool inUpdateCaretPropertiesCore;

		void UpdateCaretPropertiesCore(bool forceInvalidateVisual) {
			if (layer.HexView.IsClosed)
				return;
			StopTimer();
			var line = hexCaret.ContainingHexViewLine;
			oldSelectionState = new SelectionState(layer.HexView.Selection);
			bool oldDrawCaretShape = drawCaretShape;
			drawCaretShape = line.VisibilityState != VSTF.VisibilityState.Unattached;
			bool drawOverwriteMode = OverwriteMode;

			var valuesCaretRect = GetCaretRect(line, drawOverwriteMode, HexColumnType.Values, line.BufferLine.ValueCells.GetCell(hexCaret.CurrentPosition.ValuePosition.BufferPosition), hexCaret.CurrentPosition.ValuePosition.CellPosition);
			var asciiCaretRect = GetCaretRect(line, drawOverwriteMode, HexColumnType.Ascii, line.BufferLine.AsciiCells.GetCell(hexCaret.CurrentPosition.AsciiPosition.BufferPosition), hexCaret.CurrentPosition.AsciiPosition.CellPosition);

			if (drawCaretShape) {
				if (!imeStarted && layer.HexView.VisualElement.IsFocused && IsWindowActive && IsHexViewVisible)
					StartTimer();
			}
			else
				layer.Opacity = 0;

			var invalidateVisual = valuesCaretGeometry.SetProperties(valuesCaretRect, drawCaretShape, drawOverwriteMode);
			invalidateVisual |= asciiCaretGeometry.SetProperties(asciiCaretRect, drawCaretShape, drawOverwriteMode);
			invalidateVisual |= forceInvalidateVisual || oldDrawCaretShape != drawCaretShape;
			if (invalidateVisual)
				InvalidateVisual();
		}

		static Rect ToRect(Collection<VSTF.TextBounds> collection) {
			double left = double.PositiveInfinity, right = double.NegativeInfinity;
			double top = double.PositiveInfinity, bottom = double.NegativeInfinity;
			foreach (var textBounds in collection) {
				left = Math.Min(left, textBounds.Left);
				right = Math.Max(right, textBounds.Right);
				top = Math.Min(top, textBounds.TextTop);
				bottom = Math.Max(bottom, textBounds.TextBottom);
			}
			bool b = left != double.PositiveInfinity && right != double.NegativeInfinity &&
				top != double.PositiveInfinity && bottom != double.NegativeInfinity;
			if (!b)
				return default;
			if (left > right)
				right = left;
			if (top > bottom)
				bottom = top;
			return new Rect(left, top, right - left, bottom - top);
		}

		Rect GetCaretRect(HexViewLine line, bool drawOverwriteMode, HexColumnType column, HexCell? cell, int cellPosition) {
			if (cell is null)
				return new Rect();

			int linePosition = cell.CellSpan.Start + Math.Max(0, Math.Min(cell.CellSpan.Length - 1, cellPosition));
			if (hexCaret.CurrentPosition.ActiveColumn != column) {
				var r = ToRect(line.GetNormalizedTextBounds(cell.CellSpan));
				return new Rect(r.X, r.Bottom - INACTIVE_CARET_HEIGHT, r.Width, INACTIVE_CARET_HEIGHT);
			}
			else if (drawOverwriteMode) {
				var textBounds = line.GetExtendedCharacterBounds(linePosition);
				var left = textBounds.Left;
				var top = line.TextTop;
				var width = textBounds.Width;
				var height = line.TextHeight;
				return new Rect(left, top, width, height);
			}
			else {
				double left;
				if (linePosition != 0 && linePosition <= line.BufferLine.Text.Length)
					left = line.GetExtendedCharacterBounds(linePosition - 1).Trailing;
				else
					left = line.GetExtendedCharacterBounds(linePosition).Leading;
				var top = line.TextTop;
				var width = TE.SystemTextCaret.CaretWidth;
				var height = line.TextHeight;
				return new Rect(left, top, width, height);
			}
		}

		void StopTimer() {
			dispatcherTimer?.Stop();
			dispatcherTimer = null;
		}

		void StartTimer() {
			if (dispatcherTimer is not null)
				throw new InvalidOperationException();
			// Make sure the caret doesn't blink when it's moved
			layer.Opacity = 1;
			var blinkTimeMs = TE.SystemTextCaret.BlinkTimeMilliSeconds;
			if (blinkTimeMs > 0)
				dispatcherTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(blinkTimeMs), DispatcherPriority.Background, OnToggleBlink);
		}

		void OnToggleBlink(object? sender, EventArgs e) =>
			layer.Opacity = layer.Opacity == 0 ? 1 : 0;

		public override void Render(DrawingContext drawingContext) {
			base.Render(drawingContext);
			Debug2.Assert((activeCaretBrush is null) == (activeOverwriteCaretBrush is null));
			Debug2.Assert((inactiveCaretBrush is null) == (inactiveOverwriteCaretBrush is null));
			Debug2.Assert((activeCaretBrush is null) == (inactiveCaretBrush is null));
			if (activeCaretBrush is null) {
				InitializeBrushes(out activeCaretBrush, out activeOverwriteCaretBrush, activeCaretClassificationType);
				InitializeBrushes(out inactiveCaretBrush, out inactiveOverwriteCaretBrush, inactiveCaretClassificationType);
			}
			if (preeditText is not null)
				DrawPreeditText(drawingContext, ActiveColumn == HexColumnType.Values ? valuesCaretGeometry : asciiCaretGeometry, preeditText);
			DrawCaret(drawingContext, valuesCaretGeometry, ActiveColumn == HexColumnType.Values);
			DrawCaret(drawingContext, asciiCaretGeometry, ActiveColumn == HexColumnType.Ascii);
		}

		void DrawPreeditText(DrawingContext drawingContext, CaretGeometry caretGeometry, string preeditText) {
			if (caretGeometry.Geometry is null)
				return;
			var rect = caretGeometry.Rect;
			var props = classificationFormatMap.DefaultTextProperties;
			var text = new FormattedText(preeditText, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, props.Typeface, props.FontRenderingEmSize, activeCaretBrush);
			text.SetTextDecorations(TextDecorations.Underline);
			if (layer.HexView.Background is IBrush background)
				drawingContext.FillRectangle(background, new Rect(rect.Left, rect.Top, text.WidthIncludingTrailingWhitespace, rect.Height));
			drawingContext.DrawText(text, rect.TopLeft);
		}

		void DrawCaret(DrawingContext drawingContext, CaretGeometry caretGeometry, bool isActive) {
			var geo = caretGeometry.Geometry;
			if (geo is null)
				return;
			var caretBrush = isActive ? activeCaretBrush : inactiveCaretBrush;
			var overwriteCaretBrush = isActive ? activeOverwriteCaretBrush : inactiveOverwriteCaretBrush;
			drawingContext.DrawGeometry(caretGeometry.IsOverwriteMode ? overwriteCaretBrush : caretBrush, null, geo);
		}

		void InitializeBrushes(out IBrush brush, out IBrush overwriteBrush, VSTC.IClassificationType classificationType) {
			var props = classificationFormatMap.GetTextProperties(classificationType);
			if (!props.BackgroundBrushEmpty)
				brush = props.BackgroundBrush;
			else {
				Debug.Assert(!classificationFormatMap.DefaultTextProperties.ForegroundBrushEmpty);
				brush = classificationFormatMap.DefaultTextProperties.ForegroundBrush;
				if (classificationFormatMap.DefaultTextProperties.ForegroundBrushEmpty)
					brush = Brushes.Black;
			}
			brush = brush.ToImmutable();

			// Only solid colour brushes get the overwrite caret's opacity
			overwriteBrush = brush is ISolidColorBrush solidBrush ? new ImmutableSolidColorBrush(solidBrush.Color, 0.5) : brush;
		}

		sealed class CaretGeometry {
			public bool IsOverwriteMode { get; private set; }
			public Rect Rect => rect;

			public Geometry? Geometry {
				get {
					if (!visible) {
						Debug2.Assert(geometry is null);
						return null;
					}
					if (geometry is null)
						geometry = new RectangleGeometry(rect);
					return geometry;
				}
			}
			Geometry? geometry;
			Rect rect;
			bool visible;

			public CaretGeometry() {
				rect = default;
				IsOverwriteMode = false;
			}

			public bool SetProperties(Rect rect, bool visible, bool overwriteMode) {
				var samePos = this.rect == rect && this.visible == visible;
				if (samePos && IsOverwriteMode == overwriteMode)
					return false;

				if (!samePos)
					geometry = null;
				this.rect = rect;
				this.visible = visible;
				IsOverwriteMode = overwriteMode;
				return true;
			}
		}

		public void Dispose() {
			StopTimer();
			layer.HexView.Selection.SelectionChanged -= Selection_SelectionChanged;
			layer.HexView.VisualElement.RemoveHandler(GotFocusEvent, VisualElement_GotKeyboardFocus);
			layer.HexView.VisualElement.RemoveHandler(LostFocusEvent, VisualElement_LostKeyboardFocus);
			if (wpfHexViewImpl is not null) {
				wpfHexViewImpl.IsVisibleInWindowChanged -= VisualElement_IsVisibleChanged;
				wpfHexViewImpl.IsWindowActiveChanged -= HexView_IsWindowActiveChanged;
			}
			classificationFormatMap.ClassificationFormatMappingChanged -= ClassificationFormatMap_ClassificationFormatMappingChanged;
		}
	}
}
