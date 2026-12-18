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
using System.ComponentModel.Composition;
using System.Diagnostics;
using Avalonia;
using Avalonia.Input;
using Avalonia.Interactivity;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer {
	[Export(typeof(IMouseProcessorProvider))]
	[Name(PredefinedDsMouseProcessorProviders.DocumentViewer)]
	[ContentType(ContentTypes.Any)]
	[TextViewRole(PredefinedDsTextViewRoles.DocumentViewer)]
	sealed class DocumentViewerMouseProcessorProvider : IMouseProcessorProvider {
		public IMouseProcessor GetAssociatedProcessor(IAvaloniaTextView wpfTextView) =>
			wpfTextView.Properties.GetOrCreateSingletonProperty(typeof(DocumentViewerMouseProcessor), () => new DocumentViewerMouseProcessor(wpfTextView));
	}

	sealed class DocumentViewerMouseProcessor : MouseProcessorBase {
		readonly IAvaloniaTextView wpfTextView;

		public DocumentViewerMouseProcessor(IAvaloniaTextView wpfTextView) {
			this.wpfTextView = wpfTextView ?? throw new ArgumentNullException(nameof(wpfTextView));
			wpfTextView.Closed += WpfTextView_Closed;
			wpfTextView.LayoutChanged += WpfTextView_LayoutChanged;
			wpfTextView.VisualElement.AddHandler(InputElement.KeyDownEvent, VisualElement_PreviewKeyDown, RoutingStrategies.Tunnel);
			wpfTextView.VisualElement.AddHandler(InputElement.KeyUpEvent, VisualElement_PreviewKeyUp, RoutingStrategies.Tunnel);
		}

		DocumentViewer TryGetDocumentViewer() {
			if (__documentViewer is null)
				__documentViewer = DocumentViewer.TryGetInstance(wpfTextView);
			return __documentViewer;
		}
		DocumentViewer? __documentViewer;

		readonly struct MouseReferenceInfo {
			public SpanData<ReferenceInfo>? SpanData { get; }
			public SpanData<ReferenceInfo>? RealSpanData { get; }
			readonly int virtualSpaces;
			readonly int position;
			readonly int versionNumber;

			public bool IsClickable(KeyModifiers modifiers) => SpanData is not null || (RealSpanData is not null && modifiers == KeyModifiers.Control);

			public MouseReferenceInfo(SpanData<ReferenceInfo>? spanData, SpanData<ReferenceInfo>? realSpanData, VirtualSnapshotPoint point) {
				SpanData = spanData;
				RealSpanData = realSpanData;
				virtualSpaces = point.VirtualSpaces;
				position = point.Position.Position;
				versionNumber = point.Position.Snapshot.Version.VersionNumber;
			}

			public bool IsSamePoint(MouseReferenceInfo other) =>
				other.virtualSpaces == virtualSpaces &&
				other.position == position &&
				other.versionNumber == versionNumber;
		}

		public override void PostprocessMouseLeftButtonDown(PointerPressedEventArgs e) {
			UpdatePointer(e);
			RestoreState();
			clickedRef = GetReferenceCore();
			if (clickedRef is not null)
				UpdateCursor(clickedRef.Value.IsClickable(modifiers));
		}

		// Pointer position (view coordinates) while the pointer is over the view, and the modifier keys of the last
		// pointer or key event
		Point? pointerPosition;
		KeyModifiers modifiers;
		static readonly Cursor handCursor = new Cursor(StandardCursorType.Hand);

		void UpdatePointer(PointerEventArgs e) {
			pointerPosition = e.GetPosition(wpfTextView.VisualElement);
			modifiers = e.KeyModifiers;
		}

		void UpdateCursor(bool canClick) {
			if (oldCursor is null)
				oldCursor = wpfTextView.VisualElement.Cursor;
			wpfTextView.VisualElement.Cursor = canClick ? handCursor : oldCursor;
			oldModifierKeys = modifiers;
		}

		void RestoreState() {
			if (oldCursor is not null)
				wpfTextView.VisualElement.Cursor = oldCursor;
			clickedRef = null;
			oldCursor = null;
			oldModifierKeys = modifiers;
		}

		bool CanClick(MouseReferenceInfo? newRef) {
			if (newRef is null || !newRef.Value.IsClickable(modifiers))
				return false;
			if (clickedRef is null)
				return true;
			if (!clickedRef.Value.IsClickable(modifiers))
				return false;
			return clickedRef.Value.IsSamePoint(newRef.Value);
		}

		public override void PostprocessMouseLeftButtonUp(PointerEventArgs e) {
			UpdatePointer(e);
			try {
				var newRef = GetReferenceCore();
				if (!CanClick(newRef))
					return;
				Debug2.Assert(newRef is not null);
				var documentViewer = TryGetDocumentViewer();
				if (documentViewer is null)
					return;
				if (newRef?.RealSpanData is null)
					return;

				bool newTab = (modifiers & KeyModifiers.Control) != 0;
				e.Handled = documentViewer.GoTo(newRef.Value.RealSpanData, newTab, false, true, true, MoveCaretOptions.None);
			}
			finally {
				RestoreState();
				if (CanClick(GetReferenceCore()))
					UpdateCursor(true);
			}
		}

		void UpdateMouseCursor() =>
			UpdateCursor(CanClick(GetReferenceCore()));

		public override void PostprocessMouseMove(PointerEventArgs e) {
			UpdatePointer(e);
			UpdateMouseCursor();
		}

		MouseReferenceInfo? GetReferenceCore() {
			if (modifiers != KeyModifiers.None && modifiers != KeyModifiers.Control)
				return null;
			if (pointerPosition is null)
				return null;

			var documentViewer = TryGetDocumentViewer();
			if (documentViewer is null)
				return null;

			var loc = MouseLocation.Create(documentViewer.TextView, pointerPosition.Value, insertionPosition: false);
			if (loc is null)
				return null;
			if (loc.Position.IsInVirtualSpace)
				return new MouseReferenceInfo(null, null, loc.Position);
			int pos = loc.Position.Position.Position;
			var spanData = documentViewer.Content.ReferenceCollection.Find(pos, false);
			if (spanData is null)
				return new MouseReferenceInfo(null, spanData, loc.Position);
			if (spanData.Value.Data.NoFollow)
				return new MouseReferenceInfo(null, null, loc.Position);
			if (spanData.Value.Data.Reference is null)
				return new MouseReferenceInfo(null, spanData, loc.Position);
			if (modifiers != KeyModifiers.Control) {
				if (spanData.Value.Data.IsDefinition)
					return new MouseReferenceInfo(null, spanData, loc.Position);
				if (spanData.Value.Data.IsLocal)
					return new MouseReferenceInfo(null, spanData, loc.Position);
			}

			return new MouseReferenceInfo(spanData, spanData, loc.Position);
		}
		MouseReferenceInfo? clickedRef;
		Cursor? oldCursor;

		public override void PostprocessMouseLeave(PointerEventArgs e) {
			modifiers = e.KeyModifiers;
			RestoreState();
			pointerPosition = null;
		}

		void WpfTextView_LayoutChanged(object? sender, TextViewLayoutChangedEventArgs e) {
			if (e.OldSnapshot != e.NewSnapshot)
				RestoreState();
		}

		void VisualElement_PreviewKeyDown(object? sender, KeyEventArgs e) => UpdateModifiers(e, true);
		void VisualElement_PreviewKeyUp(object? sender, KeyEventArgs e) => UpdateModifiers(e, false);
		void UpdateModifiers(KeyEventArgs e, bool isKeyDown) {
			modifiers = GetModifiers(e, isKeyDown);
			if (oldModifierKeys != modifiers)
				UpdateMouseCursor();
		}
		KeyModifiers oldModifierKeys;

		// Some platforms (X11) report the modifiers as they were before the event, so a modifier key event sets its own flag
		static KeyModifiers GetModifiers(KeyEventArgs e, bool isKeyDown) {
			var flag = e.Key switch {
				Key.LeftCtrl or Key.RightCtrl => KeyModifiers.Control,
				Key.LeftShift or Key.RightShift => KeyModifiers.Shift,
				Key.LeftAlt or Key.RightAlt => KeyModifiers.Alt,
				Key.LWin or Key.RWin => KeyModifiers.Meta,
				_ => KeyModifiers.None,
			};
			return isKeyDown ? e.KeyModifiers | flag : e.KeyModifiers & ~flag;
		}

		void WpfTextView_Closed(object? sender, EventArgs e) {
			wpfTextView.Closed -= WpfTextView_Closed;
			wpfTextView.LayoutChanged -= WpfTextView_LayoutChanged;
			wpfTextView.VisualElement.RemoveHandler(InputElement.KeyDownEvent, VisualElement_PreviewKeyDown);
			wpfTextView.VisualElement.RemoveHandler(InputElement.KeyUpEvent, VisualElement_PreviewKeyUp);
		}
	}
}
