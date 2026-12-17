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
using System.Linq;
using Avalonia;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor {
	sealed class TextCaret : ITextCaret {
		public double Left => textCaretLayer.Left;
		public double Right => textCaretLayer.Right;
		public double Top => textCaretLayer.Top;
		public double Bottom => textCaretLayer.Bottom;
		public double Width => textCaretLayer.Width;
		public double Height => textCaretLayer.Height;
		public bool InVirtualSpace => currentPosition.VirtualSpaces > 0;
		public bool OverwriteMode => textCaretLayer.OverwriteMode;
		public ITextViewLine ContainingTextViewLine => GetLine(currentPosition.Position, Affinity)!;
		internal VirtualSnapshotPoint CurrentPosition => currentPosition;
		PositionAffinity Affinity { get; set; }

		public bool IsHidden {
			get => textCaretLayer.IsHidden;
			set => textCaretLayer.IsHidden = value;
		}

		public event EventHandler<CaretPositionChangedEventArgs>? PositionChanged;
		public CaretPosition Position => new CaretPosition(currentPosition, textView.BufferGraph.CreateMappingPoint(currentPosition.Position, PointTrackingMode.Positive), Affinity);
		VirtualSnapshotPoint currentPosition;

		readonly IAvaloniaTextView textView;
		readonly ISmartIndentationService smartIndentationService;
		readonly TextCaretLayer textCaretLayer;
		readonly ImeClient imeClient;
		bool compositionStarted;
		double preferredXCoordinate;

		public TextCaret(IAvaloniaTextView textView, IAdornmentLayer caretLayer, ISmartIndentationService smartIndentationService, IClassificationFormatMap classificationFormatMap) {
			if (caretLayer is null)
				throw new ArgumentNullException(nameof(caretLayer));
			if (classificationFormatMap is null)
				throw new ArgumentNullException(nameof(classificationFormatMap));
			this.textView = textView ?? throw new ArgumentNullException(nameof(textView));
			imeClient = new ImeClient(this);
			this.smartIndentationService = smartIndentationService ?? throw new ArgumentNullException(nameof(smartIndentationService));
			preferredXCoordinate = 0;
			__preferredYCoordinate = 0;
			Affinity = PositionAffinity.Successor;
			currentPosition = new VirtualSnapshotPoint(textView.TextSnapshot, 0);
			textView.TextBuffer.ChangedHighPriority += TextBuffer_ChangedHighPriority;
			textView.TextBuffer.ContentTypeChanged += TextBuffer_ContentTypeChanged;
			textView.Options.OptionChanged += Options_OptionChanged;
			textView.VisualElement.AddHandler(InputElement.LostFocusEvent, VisualElement_LostKeyboardFocus, RoutingStrategies.Bubble, true);
			textView.VisualElement.AddHandler(InputElement.TextInputMethodClientRequestedEvent, VisualElement_TextInputMethodClientRequested);
			textView.LayoutChanged += TextView_LayoutChanged;
			textCaretLayer = new TextCaretLayer(this, caretLayer, classificationFormatMap);
			UpdateInputMethodEnabled();
		}

		void TextView_LayoutChanged(object? sender, TextViewLayoutChangedEventArgs e) {
			if (e.OldSnapshot != e.NewSnapshot)
				OnImplicitCaretPositionChanged();
			if (compositionStarted)
				MoveImeCompositionWindow();
		}

		void VisualElement_LostKeyboardFocus(object? sender, FocusChangedEventArgs e) => StopIME();

		void VisualElement_TextInputMethodClientRequested(object? sender, TextInputMethodClientRequestedEventArgs e) {
			if (ReferenceEquals(e.Source, textView.VisualElement))
				e.Client = imeClient;
		}

		void UpdateInputMethodEnabled() => InputMethod.SetIsInputMethodEnabled(textView.VisualElement, !textView.Options.DoesViewProhibitUserInput());

		void StopIME() {
			if (!compositionStarted)
				return;
			compositionStarted = false;
			textCaretLayer.PreeditText = null;
			textCaretLayer.SetImeStarted(false);
		}

		// The input method's composition text is shown at the caret (preedit)
		sealed class ImeClient : TextInputMethodClient {
			readonly TextCaret owner;

			public ImeClient(TextCaret owner) => this.owner = owner;

			public override Visual TextViewVisual => owner.textView.VisualElement;
			public override bool SupportsPreedit => true;
			public override bool SupportsSurroundingText => false;
			public override string SurroundingText => string.Empty;
			public override Rect CursorRectangle => owner.GetImeCursorRectangle();
			public override Avalonia.Input.TextInput.TextSelection Selection {
				get => default;
				set { }
			}

			public override void SetPreeditText(string? preeditText) => owner.SetPreeditText(preeditText);
			public void OnCursorRectangleChanged() => RaiseCursorRectangleChanged();
		}

		void SetPreeditText(string? preeditText) {
			if (textView.IsClosed)
				return;
			if (string.IsNullOrEmpty(preeditText)) {
				StopIME();
				return;
			}
			if (!compositionStarted) {
				compositionStarted = true;
				EnsureVisible();
				textCaretLayer.SetImeStarted(true);
				MoveImeCompositionWindow();
			}
			textCaretLayer.PreeditText = preeditText;
		}

		void MoveImeCompositionWindow() => imeClient.OnCursorRectangleChanged();

		// The caret's bounds in view coordinates: the input method shows its candidate window next to it
		Rect GetImeCursorRectangle() {
			var line = ContainingTextViewLine;
			if (line.VisibilityState == VisibilityState.Unattached)
				return default;
			var charBounds = line.GetExtendedCharacterBounds(currentPosition);
			return new Rect(charBounds.Left - textView.ViewportLeft, charBounds.TextTop - textView.ViewportTop, textCaretLayer.Width, charBounds.TextHeight);
		}

		void Options_OptionChanged(object? sender, EditorOptionChangedEventArgs e) {
			if (e.OptionId == DefaultTextViewOptions.UseVirtualSpaceName) {
				if (currentPosition.VirtualSpaces > 0 && textView.Selection.Mode != TextSelectionMode.Box && !textView.Options.IsVirtualSpaceEnabled())
					MoveTo(currentPosition.Position);
			}
			else if (e.OptionId == DefaultTextViewOptions.OverwriteModeName)
				textCaretLayer.OverwriteMode = textView.Options.IsOverwriteModeEnabled();
			else if (e.OptionId == DefaultTextViewOptions.ViewProhibitUserInputName)
				UpdateInputMethodEnabled();
		}

		void TextBuffer_ContentTypeChanged(object? sender, ContentTypeChangedEventArgs e) =>
			// The value is cached, make sure it uses the latest snapshot
			OnImplicitCaretPositionChanged();

		void TextBuffer_ChangedHighPriority(object? sender, TextContentChangedEventArgs e) {
			// The value is cached, make sure it uses the latest snapshot
			OnImplicitCaretPositionChanged();
			if (textView.Options.IsAutoScrollEnabled()) {
				// Delay this so we don't cause extra events to be raised inside the Changed event
				Dispatcher.UIThread.Post(AutoScrollCaret, DispatcherPriority.Normal);
			}
		}

		void AutoScrollCaret() {
			if (textView.IsClosed)
				return;
			if (!textView.Options.IsAutoScrollEnabled())
				return;
			var line = ContainingTextViewLine;
			if (line.IsLastDocumentLine()) {
				MoveTo(line.End);
				if (textView.ViewportHeight != 0)
					EnsureVisible();
			}
		}

		void OnImplicitCaretPositionChanged() => SetPositionCore(currentPosition.TranslateTo(textView.TextSnapshot));

		void SetPositionCore(VirtualSnapshotPoint bufferPosition) {
			if (currentPosition != bufferPosition) {
				currentPosition = bufferPosition;
				textCaretLayer.CaretPositionChanged();
				if (compositionStarted)
					MoveImeCompositionWindow();
			}
		}

		void SetExplicitPosition(VirtualSnapshotPoint bufferPosition) {
			var oldPos = Position;
			SetPositionCore(bufferPosition);
			var newPos = Position;
			if (oldPos != newPos)
				PositionChanged?.Invoke(this, new CaretPositionChangedEventArgs(textView, oldPos, newPos));
		}

		public void EnsureVisible() {
			var line = ContainingTextViewLine;
			if (line.VisibilityState != VisibilityState.FullyVisible) {
				ViewRelativePosition relativeTo;
				var firstVisibleLine = textView.TextViewLines?.FirstVisibleLine;
				if (firstVisibleLine is null || !firstVisibleLine.IsVisible())
					relativeTo = ViewRelativePosition.Top;
				else if (line.Start.Position <= firstVisibleLine.Start.Position)
					relativeTo = ViewRelativePosition.Top;
				else
					relativeTo = ViewRelativePosition.Bottom;
				textView.DisplayTextLineContainingBufferPosition(line.Start, 0, relativeTo);
			}

			double left = textCaretLayer.Left;
			double right = textCaretLayer.Right;

			double availWidth = Math.Max(0, textView.ViewportWidth - textCaretLayer.Width);
			double extraScroll;
			if (availWidth >= WpfTextViewConstants.EXTRA_HORIZONTAL_WIDTH)
				extraScroll = WpfTextViewConstants.EXTRA_HORIZONTAL_WIDTH;
			else
				extraScroll = availWidth / 2;
			if (textView.ViewportWidth == 0) {
				// Don't do anything if there's zero width. This can happen during
				// startup when code accesses the caret before the window is shown.
			}
			else if (left < textView.ViewportLeft)
				textView.ViewportLeft = left - extraScroll;
			else if (right > textView.ViewportRight)
				textView.ViewportLeft = right + extraScroll - textView.ViewportWidth;
		}

		bool CanAutoIndent(ITextViewLine line) {
			if (line.Start != line.End)
				return false;
			if (textView.Options.IsVirtualSpaceEnabled())
				return false;
			if (textView.Selection.Mode != TextSelectionMode.Stream)
				return false;

			return true;
		}

		VirtualSnapshotPoint FilterColumn(VirtualSnapshotPoint pos) {
			if (!pos.IsInVirtualSpace)
				return pos;
			if (textView.Options.IsVirtualSpaceEnabled())
				return pos;
			if (textView.Selection.Mode != TextSelectionMode.Stream)
				return pos;
			return new VirtualSnapshotPoint(pos.Position);
		}

		public CaretPosition MoveTo(ITextViewLine textLine) =>
			MoveTo(textLine, preferredXCoordinate, false, true, true);
		public CaretPosition MoveTo(ITextViewLine textLine, double xCoordinate) =>
			MoveTo(textLine, xCoordinate, true, true, true);
		public CaretPosition MoveTo(ITextViewLine textLine, double xCoordinate, bool captureHorizontalPosition) =>
			MoveTo(textLine, xCoordinate, captureHorizontalPosition, true, true);
		CaretPosition MoveTo(ITextViewLine textLine, double xCoordinate, bool captureHorizontalPosition, bool captureVerticalPosition, bool canAutoIndent) {
			if (textLine is null)
				throw new ArgumentNullException(nameof(textLine));

			bool filterPos = true;
			// Don't auto indent if it's at column 0
			if (canAutoIndent && CanAutoIndent(textLine) && xCoordinate > textLine.TextRight) {
				if (textView is IAvaloniaTextView wpfView) {
					int indentation = IndentHelper.GetDesiredIndentation(textView, smartIndentationService, textLine.Start.GetContainingLine()) ?? 0;
					var textBounds = textLine.GetExtendedCharacterBounds(new VirtualSnapshotPoint(textLine.Start, indentation));
					xCoordinate = textBounds.Leading;
					filterPos = false;
				}
			}

			var bufferPosition = textLine.GetInsertionBufferPositionFromXCoordinate(xCoordinate);
			Affinity = textLine.IsLastTextViewLineForSnapshotLine || bufferPosition.Position != textLine.End ? PositionAffinity.Successor : PositionAffinity.Predecessor;
			if (filterPos)
				bufferPosition = FilterColumn(bufferPosition);
			SetExplicitPosition(bufferPosition);
			if (captureHorizontalPosition)
				preferredXCoordinate = Left;
			if (captureVerticalPosition)
				SavePreferredYCoordinate();
			return Position;
		}

		public CaretPosition MoveTo(SnapshotPoint bufferPosition) =>
			MoveTo(new VirtualSnapshotPoint(bufferPosition));
		public CaretPosition MoveTo(SnapshotPoint bufferPosition, PositionAffinity caretAffinity) =>
			MoveTo(new VirtualSnapshotPoint(bufferPosition), caretAffinity);
		public CaretPosition MoveTo(SnapshotPoint bufferPosition, PositionAffinity caretAffinity, bool captureHorizontalPosition) =>
			MoveTo(new VirtualSnapshotPoint(bufferPosition), caretAffinity, captureHorizontalPosition);

		public CaretPosition MoveTo(VirtualSnapshotPoint bufferPosition) =>
			MoveTo(bufferPosition, PositionAffinity.Successor);
		public CaretPosition MoveTo(VirtualSnapshotPoint bufferPosition, PositionAffinity caretAffinity) =>
			MoveTo(bufferPosition, caretAffinity, true);
		public CaretPosition MoveTo(VirtualSnapshotPoint bufferPosition, PositionAffinity caretAffinity, bool captureHorizontalPosition) {
			if (bufferPosition.Position.Snapshot != textView.TextSnapshot)
				throw new ArgumentException();

			Affinity = caretAffinity;
			// Don't call FilterColumn() or pressing END on an empty line won't indent it to a virtual column
			//bufferPosition = FilterColumn(bufferPosition);
			SetExplicitPosition(bufferPosition);
			if (captureHorizontalPosition)
				preferredXCoordinate = Left;
			SavePreferredYCoordinate();
			return Position;
		}

		public CaretPosition MoveToNextCaretPosition() {
			if (textView.Options.IsVirtualSpaceEnabled() || textView.Selection.Mode == TextSelectionMode.Box) {
				bool useVirtSpaces;
				if (currentPosition.VirtualSpaces > 0)
					useVirtSpaces = true;
				else {
					var snapshotLine = currentPosition.Position.GetContainingLine();
					useVirtSpaces = currentPosition.Position >= snapshotLine.End;
				}
				if (useVirtSpaces) {
					if (currentPosition.VirtualSpaces != int.MaxValue)
						return MoveTo(new VirtualSnapshotPoint(currentPosition.Position, currentPosition.VirtualSpaces + 1));
					return Position;
				}
			}
			if (currentPosition.Position.Position == currentPosition.Position.Snapshot.Length)
				return Position;

			var line = textView.GetTextViewLineContainingBufferPosition(currentPosition.Position);
			var span = line.GetTextElementSpan(currentPosition.Position);
			return MoveTo(span.End);
		}

		public CaretPosition MoveToPreviousCaretPosition() {
			if (currentPosition.VirtualSpaces > 0 && (textView.Options.IsVirtualSpaceEnabled() || textView.Selection.Mode == TextSelectionMode.Box))
				return MoveTo(new VirtualSnapshotPoint(currentPosition.Position, currentPosition.VirtualSpaces - 1));
			if (currentPosition.Position.Position == 0)
				return Position;

			var currentLine = textView.GetTextViewLineContainingBufferPosition(currentPosition.Position);
			var span = currentLine.GetTextElementSpan(currentPosition.Position);
			var newPos = span.Start;
			if (currentPosition.VirtualSpaces == 0 && newPos.Position != 0) {
				newPos -= 1;
				var line = textView.GetTextViewLineContainingBufferPosition(newPos);
				if (line.IsLastTextViewLineForSnapshotLine && newPos > line.End)
					newPos = line.End;
				newPos = line.GetTextElementSpan(newPos).Start;
			}
			if (textView.Options.IsVirtualSpaceEnabled() || textView.Selection.Mode == TextSelectionMode.Box) {
				var line = textView.GetTextViewLineContainingBufferPosition(newPos);
				if (line.ExtentIncludingLineBreak != currentLine.ExtentIncludingLineBreak)
					newPos = currentLine.Start;
			}
			return MoveTo(newPos);
		}

		double PreferredYCoordinate => Math.Min(__preferredYCoordinate, textView.ViewportHeight) + textView.ViewportTop;
		double __preferredYCoordinate;

		ITextViewLine? GetVisibleCaretLine() {
			if (textView.TextViewLines is null)
				return null;
			var line = ContainingTextViewLine;
			if (line.IsVisible())
				return line;
			var firstVisLine = textView.TextViewLines.FirstVisibleLine;
			// Don't return FirstVisibleLine/LastVisibleLine since they will return a hidden line if it fails to find a visible line
			if (line.Start.TranslateTo(textView.TextSnapshot, PointTrackingMode.Negative) <= firstVisLine.Start.TranslateTo(textView.TextSnapshot, PointTrackingMode.Negative))
				return textView.TextViewLines.FirstOrDefault(a => a.IsVisible());
			return textView.TextViewLines.LastOrDefault(a => a.IsVisible());
		}

		void SavePreferredYCoordinate() {
			var line = GetVisibleCaretLine();
			if (line is not null)
				__preferredYCoordinate = (line.Top + line.Bottom) / 2 - textView.ViewportTop;
			else
				__preferredYCoordinate = 0;
		}

		public CaretPosition MoveToPreferredCoordinates() {
			var textLine = textView.TextViewLines.GetTextViewLineContainingYCoordinate(PreferredYCoordinate);
			if (textLine is null || !textLine.IsVisible())
				textLine = PreferredYCoordinate <= textView.ViewportTop ? textView.TextViewLines.FirstVisibleLine : textView.TextViewLines.LastVisibleLine;
			return MoveTo(textLine, preferredXCoordinate, false, false, true);
		}

		ITextViewLine? GetLine(SnapshotPoint bufferPosition, PositionAffinity affinity) {
			bufferPosition = bufferPosition.TranslateTo(textView.TextSnapshot, GetPointTrackingMode(affinity));
			var line = textView.GetTextViewLineContainingBufferPosition(bufferPosition);
			if (line is null)
				return null;
			if (affinity == PositionAffinity.Successor)
				return line;
			if (line.Start.Position == 0 || line.Start != bufferPosition)
				return line;
			if (bufferPosition.GetContainingLine().Start == bufferPosition)
				return line;
			return textView.GetTextViewLineContainingBufferPosition(bufferPosition - 1);
		}

		static PointTrackingMode GetPointTrackingMode(PositionAffinity affinity) => affinity == PositionAffinity.Predecessor ? PointTrackingMode.Negative : PointTrackingMode.Positive;

		public void Dispose() {
			StopIME();
			textView.TextBuffer.ChangedHighPriority -= TextBuffer_ChangedHighPriority;
			textView.TextBuffer.ContentTypeChanged -= TextBuffer_ContentTypeChanged;
			textView.Options.OptionChanged -= Options_OptionChanged;
			textView.VisualElement.RemoveHandler(InputElement.LostFocusEvent, VisualElement_LostKeyboardFocus);
			textView.VisualElement.RemoveHandler(InputElement.TextInputMethodClientRequestedEvent, VisualElement_TextInputMethodClientRequested);
			textView.LayoutChanged -= TextView_LayoutChanged;
			textCaretLayer.Dispose();
		}
	}
}
