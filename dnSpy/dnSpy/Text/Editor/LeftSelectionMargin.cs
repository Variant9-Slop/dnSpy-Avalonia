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
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using dnSpy.Contracts.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor {
	[Export(typeof(IAvaloniaTextViewMarginProvider))]
	[MarginContainer(PredefinedMarginNames.Left)]
	[Name(PredefinedMarginNames.LeftSelection)]
	[ContentType(ContentTypes.Text)]
	[TextViewRole(PredefinedTextViewRoles.Interactive)]
	sealed class LeftSelectionMarginProvider : IAvaloniaTextViewMarginProvider {
		readonly IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider;
		readonly IEditorOperationsFactoryService editorOperationsFactoryService;

		[ImportingConstructor]
		LeftSelectionMarginProvider(IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider, IEditorOperationsFactoryService editorOperationsFactoryService) {
			this.wpfTextViewMarginProviderCollectionProvider = wpfTextViewMarginProviderCollectionProvider;
			this.editorOperationsFactoryService = editorOperationsFactoryService;
		}

		public IAvaloniaTextViewMargin? CreateMargin(IAvaloniaTextViewHost wpfTextViewHost, IAvaloniaTextViewMargin marginContainer) =>
			new LeftSelectionMargin(wpfTextViewMarginProviderCollectionProvider, wpfTextViewHost, editorOperationsFactoryService.GetEditorOperations(wpfTextViewHost.TextView));
	}

	sealed class LeftSelectionMargin : WpfTextViewContainerMargin {
		readonly IAvaloniaTextViewHost wpfTextViewHost;
		readonly IEditorOperations editorOperations;
		// Zooms the margin with the text view
		readonly LayoutTransformControl zoomControl;
		static readonly Cursor arrowCursor = new Cursor(StandardCursorType.Arrow);

		public override Control VisualElement => zoomControl;

		public LeftSelectionMargin(IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider, IAvaloniaTextViewHost wpfTextViewHost, IEditorOperations editorOperations)
			: base(wpfTextViewMarginProviderCollectionProvider, wpfTextViewHost, PredefinedMarginNames.LeftSelection, false) {
			Cursor = arrowCursor;//TODO: Use an arrow pointing to the right
			zoomControl = new LayoutTransformControl { Child = this };
			this.wpfTextViewHost = wpfTextViewHost;
			this.editorOperations = editorOperations ?? throw new ArgumentNullException(nameof(editorOperations));
			wpfTextViewHost.TextView.ZoomLevelChanged += TextView_ZoomLevelChanged;
			// Make sure that the user can click anywhere in this margin so we'll get mouse events
			Background = Brushes.Transparent;
		}

		void TextView_ZoomLevelChanged(object? sender, ZoomLevelChangedEventArgs e) => zoomControl.LayoutTransform = e.ZoomTransform;
		protected override void DisposeInternal() => wpfTextViewHost.TextView.ZoomLevelChanged -= TextView_ZoomLevelChanged;

		protected override void OnPointerPressed(PointerPressedEventArgs e) {
			if (e.GetCurrentPoint(this).Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonPressed && CaptureMouse(e.Pointer)) {
				var line = MouseLocation.Create(wpfTextViewHost.TextView, e, insertionPosition: false).TextViewLine;
				editorOperations.SelectLine(line, (e.KeyModifiers & KeyModifiers.Shift) != 0);
				mouseCaptured = true;
				e.Handled = true;
				return;
			}

			base.OnPointerPressed(e);
		}
		bool mouseCaptured;

		bool CaptureMouse(IPointer pointer) {
			pointer.Capture(this);
			return pointer.Captured == this;
		}

		protected override void OnPointerMoved(PointerEventArgs e) {
			// The left button is released while another button is down
			if (e.GetCurrentPoint(this).Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonReleased) {
				if (!OnMouseLeftButtonUp(e))
					base.OnPointerMoved(e);
				return;
			}
			if (mouseCaptured) {
				var mouseLoc = MouseLocation.Create(wpfTextViewHost.TextView, e, insertionPosition: false);
				var line = mouseLoc.TextViewLine;
				editorOperations.SelectLine(line, true);
				// Needed or the scrolling will stop
				if (mouseLoc.Point.Y <= wpfTextViewHost.TextView.ViewportTop)
					editorOperations.ScrollUpAndMoveCaretIfNecessary();
				else if (mouseLoc.Point.Y >= wpfTextViewHost.TextView.ViewportBottom) {
					var lastVisLine = wpfTextViewHost.TextView.TextViewLines.LastVisibleLine;
					if (!lastVisLine.IsLastDocumentLine() || lastVisLine.VisibilityState != VisibilityState.FullyVisible)
						editorOperations.ScrollDownAndMoveCaretIfNecessary();
				}
				e.Handled = true;
				return;
			}

			base.OnPointerMoved(e);
		}

		protected override void OnPointerReleased(PointerReleasedEventArgs e) {
			if (e.GetCurrentPoint(this).Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonReleased && OnMouseLeftButtonUp(e))
				return;

			base.OnPointerReleased(e);
		}

		bool OnMouseLeftButtonUp(PointerEventArgs e) {
			if (mouseCaptured) {
				mouseCaptured = false;
				if (e.Pointer.Captured == this)
					e.Pointer.Capture(null);
				e.Handled = true;
				return true;
			}
			return false;
		}
	}
}
