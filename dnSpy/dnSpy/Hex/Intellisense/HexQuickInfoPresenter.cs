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
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Intellisense;
using dnSpy.Hex.Editor;
using VSTF = Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Intellisense {
	sealed class HexQuickInfoPresenter : HexQuickInfoPresenterBase, IHexCustomIntellisensePresenter {
		readonly Popup popup;
		// Scales the control like the hex view
		readonly LayoutTransformControl popupChild;
		readonly WpfHexView? wpfHexView;

		public HexQuickInfoPresenter(HexQuickInfoSession session)
			: base(session) {
			wpfHexView = session.HexView as WpfHexView;
			Debug2.Assert(wpfHexView is not null);
			popupChild = new LayoutTransformControl();
			popup = new Popup {
				PlacementTarget = wpfHexView?.VisualElement,
				// Offsets are relative to the top left corner of the hex view
				Placement = PlacementMode.AnchorAndGravity,
				PlacementAnchor = PopupAnchor.TopLeft,
				PlacementGravity = PopupGravity.BottomRight,
				IsVisible = false,
				IsOpen = false,
				UseLayoutRounding = true,
			};

			// It's possible that quick info gets triggered inside the space between two values but
			// the full span doesn't include that space. In that case, dismiss the session.
			var mousePos = GetMousePoint((wpfHexView as WpfHexViewImpl)?.PointerPosition);
			if (mousePos is null || !IsMouseWithinSpan(mousePos.Value))
				session.Dismiss();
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
			if (session.IsDismissed || session.HexView.IsClosed)
				return false;
			if (wpfHexView is null)
				return false;

			var point = session.TriggerPoint;
			Debug.Assert(!point.IsDefault);
			if (point.IsDefault)
				return false;

			var line = session.HexView.HexViewLines.GetHexViewLineContainingBufferPosition(point.BufferPosition);
			Debug2.Assert(line is not null && line.VisibilityState != VSTF.VisibilityState.Unattached);
			if (line is null || line.VisibilityState == VSTF.VisibilityState.Unattached)
				return false;

			// Popup offsets are in window units, so the view's zoom is applied to them
			var linePosition = line.BufferLine.GetLinePosition(point) ?? 0;
			var bounds = line.GetExtendedCharacterBounds(linePosition);
			var zoom = wpfHexView.ZoomLevel / 100;
			popup.HorizontalOffset = (bounds.Left - wpfHexView.ViewportLeft) * zoom;
			popup.VerticalOffset = (bounds.TextBottom - session.HexView.ViewportTop) * zoom;

			HexPopupHelper.SetScaleTransform(wpfHexView, popupChild);
			// Avalonia styles the popup's content only when the popup is in the logical tree
			((ISetLogicalParent)popup).SetParent(wpfHexView.VisualElement);
			popupChild.Child = control;
			popup.Child = popupChild;
			popup.IsVisible = true;
			popup.IsOpen = true;

			wpfHexView.VisualElement.PointerExited += VisualElement_MouseLeave;
			wpfHexView.VisualElement.PointerMoved += VisualElement_MouseMove;
			popupChild.AddHandler(InputElement.PointerExitedEvent, Popup_MouseLeave, RoutingStrategies.Direct, handledEventsToo: true);
			wpfHexView.Caret.PositionChanged += Caret_PositionChanged;
			wpfHexView.LayoutChanged += HexView_LayoutChanged;
			return true;
		}

		void Popup_MouseLeave(object? sender, PointerEventArgs e) => DismissIfNeeded(e);
		void VisualElement_MouseLeave(object? sender, PointerEventArgs e) => DismissIfNeeded(e);
		void HexView_LayoutChanged(object? sender, HexViewLayoutChangedEventArgs e) => session.Dismiss();
		void Caret_PositionChanged(object? sender, HexCaretPositionChangedEventArgs e) => session.Dismiss();
		void VisualElement_MouseMove(object? sender, PointerEventArgs e) => DismissIfNeeded(e);

		void DismissIfNeeded(PointerEventArgs e) {
			if (session.IsDismissed)
				return;
			if (ShouldDismiss(e))
				session.Dismiss();
		}

		bool ShouldDismiss(PointerEventArgs e) {
			Debug2.Assert(wpfHexView is not null);
			var mousePos = GetMousePoint(e.GetPosition(wpfHexView.VisualElement));
			if (mousePos is null)
				return true;
			if (IsMouseWithinSpan(mousePos.Value) && wpfHexView.VisualElement.IsPointerOver)
				return false;
			if (popupChild.IsPointerOver)
				return false;
			// Not over popup or applicable-to-span
			return true;
		}

		// Converts a pointer position relative to the hex view to a position in the view's text coordinates
		Point? GetMousePoint(Point? viewPosition) {
			if (wpfHexView is null || viewPosition is null)
				return null;
			return new Point(viewPosition.Value.X + wpfHexView.ViewportLeft, viewPosition.Value.Y + wpfHexView.ViewportTop);
		}

		bool IsMouseWithinSpan(Point mousePos) {
			var applicableToSpan = session.ApplicableToSpan;
			if (applicableToSpan.IsDefault)
				return false;
			var lines = session.HexView.HexViewLines.GetHexViewLinesIntersectingSpan(applicableToSpan.BufferSpan);
			foreach (var line in lines) {
				foreach (var bounds in line.GetNormalizedTextBounds(applicableToSpan)) {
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
			if (wpfHexView is not null) {
				wpfHexView.VisualElement.PointerExited -= VisualElement_MouseLeave;
				wpfHexView.VisualElement.PointerMoved -= VisualElement_MouseMove;
				popupChild.RemoveHandler(InputElement.PointerExitedEvent, Popup_MouseLeave);
				wpfHexView.Caret.PositionChanged -= Caret_PositionChanged;
				wpfHexView.LayoutChanged -= HexView_LayoutChanged;
			}
		}
	}
}
