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

using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Language.Intellisense {
	sealed class QuickInfoPresenter : QuickInfoPresenterBase, ICustomIntellisensePresenter {
		readonly Popup popup;
		// Scales the control like the text view
		readonly LayoutTransformControl popupChild;
		readonly IAvaloniaTextView? wpfTextView;

		public QuickInfoPresenter(IQuickInfoSession session)
			: base(session) {
			wpfTextView = session.TextView as IAvaloniaTextView;
			Debug2.Assert(wpfTextView is not null);
			popupChild = new LayoutTransformControl();
			popup = new Popup {
				PlacementTarget = wpfTextView?.VisualElement,
				// Offsets are relative to the top left corner of the text view
				Placement = PlacementMode.AnchorAndGravity,
				PlacementAnchor = PopupAnchor.TopLeft,
				PlacementGravity = PopupGravity.BottomRight,
				IsVisible = false,
				IsOpen = false,
				UseLayoutRounding = true,
			};
		}

		bool renderCalled;
		public void Render() {
			Debug.Assert(!renderCalled);
			if (renderCalled)
				return;
			renderCalled = true;
			if (!RenderCore())
				session.Dismiss();
		}

		bool RenderCore() {
			if (session.IsDismissed || session.TextView.IsClosed)
				return false;
			if (wpfTextView is null)
				return false;

			var point = session.GetTriggerPoint(session.TextView.TextSnapshot);
			Debug2.Assert(point is not null);
			if (point is null)
				return false;

			var line = session.TextView.TextViewLines.GetTextViewLineContainingBufferPosition(point.Value);
			Debug2.Assert(line is not null && line.VisibilityState != VisibilityState.Unattached);
			if (line is null || line.VisibilityState == VisibilityState.Unattached)
				return false;

			// Popup offsets are in window units, so the view's zoom is applied to them
			var bounds = line.GetExtendedCharacterBounds(point.Value);
			var zoom = wpfTextView.ZoomLevel / 100;
			popup.HorizontalOffset = (bounds.Left - wpfTextView.ViewportLeft) * zoom;
			popup.VerticalOffset = (bounds.TextBottom - session.TextView.ViewportTop) * zoom;

			PopupHelper.SetScaleTransform(wpfTextView, popupChild);
			// Avalonia styles the popup's content only when the popup is in the logical tree
			((ISetLogicalParent)popup).SetParent(wpfTextView.VisualElement);
			popupChild.Child = control;
			popup.Child = popupChild;
			popup.IsVisible = true;
			popup.IsOpen = true;

			wpfTextView.VisualElement.PointerExited += VisualElement_MouseLeave;
			wpfTextView.VisualElement.PointerMoved += VisualElement_MouseMove;
			popupChild.AddHandler(InputElement.PointerExitedEvent, Popup_MouseLeave, RoutingStrategies.Direct, handledEventsToo: true);
			wpfTextView.Caret.PositionChanged += Caret_PositionChanged;
			wpfTextView.LayoutChanged += TextView_LayoutChanged;
			return true;
		}

		void Popup_MouseLeave(object? sender, PointerEventArgs e) => DismissIfNeeded(e);
		void VisualElement_MouseLeave(object? sender, PointerEventArgs e) => DismissIfNeeded(e);
		void TextView_LayoutChanged(object? sender, TextViewLayoutChangedEventArgs e) => session.Dismiss();
		void Caret_PositionChanged(object? sender, CaretPositionChangedEventArgs e) => session.Dismiss();
		void VisualElement_MouseMove(object? sender, PointerEventArgs e) => DismissIfNeeded(e);

		void DismissIfNeeded(PointerEventArgs e) {
			if (session.IsDismissed)
				return;
			if (ShouldDismiss(e))
				session.Dismiss();
		}

		bool ShouldDismiss(PointerEventArgs e) {
			Debug2.Assert(wpfTextView is not null);
			var mousePos = GetMousePoint(e);
			if (mousePos is null)
				return true;
			if (IsMouseWithinSpan(mousePos.Value) && wpfTextView.VisualElement.IsPointerOver)
				return false;
			if (popupChild.IsPointerOver)
				return false;
			// Not over popup or applicable-to-span
			return true;
		}

		Point? GetMousePoint(PointerEventArgs e) {
			if (wpfTextView is null)
				return null;
			var mousePos = e.GetPosition(wpfTextView.VisualElement);
			return new Point(mousePos.X + wpfTextView.ViewportLeft, mousePos.Y + wpfTextView.ViewportTop);
		}

		bool IsMouseWithinSpan(Point mousePos) {
			var applicableToSpan = session.ApplicableToSpan;
			if (applicableToSpan is null)
				return false;
			var span = applicableToSpan.GetSpan(session.TextView.TextSnapshot);
			var lines = session.TextView.TextViewLines.GetTextViewLinesIntersectingSpan(span);
			foreach (var line in lines) {
				foreach (var bounds in line.GetNormalizedTextBounds(span)) {
					if (bounds.Left <= mousePos.X && mousePos.X < bounds.Right && bounds.Top <= mousePos.Y && mousePos.Y < bounds.Bottom)
						return true;
				}
			}
			return false;
		}

		void ClosePopup() {
			popup.IsOpen = false;
			popup.IsVisible = false;
			popup.Child = null;
			popupChild.Child = null;
			((ISetLogicalParent)popup).SetParent(null);
		}

		protected override void OnSessionDismissed() {
			ClosePopup();
			if (wpfTextView is not null) {
				wpfTextView.VisualElement.PointerExited -= VisualElement_MouseLeave;
				wpfTextView.VisualElement.PointerMoved -= VisualElement_MouseMove;
				popupChild.RemoveHandler(InputElement.PointerExitedEvent, Popup_MouseLeave);
				wpfTextView.Caret.PositionChanged -= Caret_PositionChanged;
				wpfTextView.LayoutChanged -= TextView_LayoutChanged;
			}
		}
	}
}
