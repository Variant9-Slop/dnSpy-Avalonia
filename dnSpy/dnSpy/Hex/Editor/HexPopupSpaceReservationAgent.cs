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
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using VSTA = Microsoft.VisualStudio.Text.Adornments;
using VSTF = Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Editor {
	sealed class HexPopupSpaceReservationAgent : HexSpaceReservationAgent {
		bool IsVisible => popup.Child is not null;
		public override bool HasFocus => IsVisible && content.IsKeyboardFocusWithin;
		public override bool IsMouseOver => IsVisible && content.IsPointerOver;
		public override event EventHandler? GotFocus;
		public override event EventHandler? LostFocus;

		readonly HexSpaceReservationManager spaceReservationManager;
		readonly WpfHexView wpfHexView;
		readonly Control content;
		readonly Popup popup;
		readonly LayoutTransformControl popupChild;
		VSTA.PopupStyles style;
		HexLineSpan lineSpan;
		double popupZoomLevel = double.NaN;

		public HexPopupSpaceReservationAgent(HexSpaceReservationManager spaceReservationManager, WpfHexView wpfHexView, HexLineSpan lineSpan, VSTA.PopupStyles style, Control content) {
			if (lineSpan.IsDefault)
				throw new ArgumentException();
			if ((style & (VSTA.PopupStyles.DismissOnMouseLeaveText | VSTA.PopupStyles.DismissOnMouseLeaveTextOrContent)) == (VSTA.PopupStyles.DismissOnMouseLeaveText | VSTA.PopupStyles.DismissOnMouseLeaveTextOrContent))
				throw new ArgumentOutOfRangeException(nameof(style));
			this.spaceReservationManager = spaceReservationManager ?? throw new ArgumentNullException(nameof(spaceReservationManager));
			this.wpfHexView = wpfHexView;
			this.lineSpan = lineSpan;
			this.style = style;
			this.content = content ?? throw new ArgumentNullException(nameof(content));
			popupChild = new LayoutTransformControl();
			popup = new Popup {
				PlacementTarget = wpfHexView.VisualElement,
				// Offsets are relative to the top left corner of the hex view
				Placement = PlacementMode.AnchorAndGravity,
				PlacementAnchor = PopupAnchor.TopLeft,
				PlacementGravity = PopupGravity.BottomRight,
				IsVisible = false,
				IsOpen = false,
				UseLayoutRounding = true,
			};
		}

		// Avalonia styles the popup's content only when the popup is in the logical tree (as its ContextMenu does,
		// the parent is set each time it opens). Done before the content is measured.
		void AttachContent() {
			((ISetLogicalParent)popup).SetParent(null);
			((ISetLogicalParent)popup).SetParent(wpfHexView.VisualElement);
			popupChild.Child = content;
			popup.Child = popupChild;
		}

		void Content_GotFocus(object? sender, FocusChangedEventArgs e) => GotFocus?.Invoke(this, EventArgs.Empty);
		void Content_LostFocus(object? sender, FocusChangedEventArgs e) => LostFocus?.Invoke(this, EventArgs.Empty);

		internal void Update(HexLineSpan lineSpan, VSTA.PopupStyles style) {
			if (lineSpan.IsDefault)
				throw new ArgumentException();
			if ((style & (VSTA.PopupStyles.DismissOnMouseLeaveText | VSTA.PopupStyles.DismissOnMouseLeaveTextOrContent)) == (VSTA.PopupStyles.DismissOnMouseLeaveText | VSTA.PopupStyles.DismissOnMouseLeaveTextOrContent))
				throw new ArgumentOutOfRangeException(nameof(style));
			this.lineSpan = lineSpan;
			this.style = style;
			wpfHexView.QueueSpaceReservationStackRefresh();
		}

		Rect? GetVisualSpanBounds() {
			var lines = wpfHexView.HexViewLines.GetHexViewLinesIntersectingSpan(lineSpan.BufferSpan);
			if (lines.Count == 0)
				return null;
			double left = double.PositiveInfinity, right = double.NegativeInfinity;
			double top = double.PositiveInfinity, bottom = double.NegativeInfinity;
			foreach (var line in lines) {
				if (!line.IsVisible())
					continue;
				foreach (var textBounds in GetTextBounds(line)) {
					left = Math.Min(left, textBounds.Left);
					right = Math.Max(right, textBounds.Right);
					top = Math.Min(top, textBounds.TextTop);
					bottom = Math.Max(bottom, textBounds.TextBottom);
				}
			}
			bool b = left != double.PositiveInfinity && right != double.NegativeInfinity &&
				top != double.PositiveInfinity && bottom != double.NegativeInfinity;
			if (!b)
				return null;
			if (left > right)
				right = left;
			if (top > bottom)
				bottom = top;
			return new Rect(left, top, right - left, bottom - top);
		}

		IList<VSTF.TextBounds> GetTextBounds(HexViewLine line) {
			if (lineSpan.IsTextSpan) {
				if (lineSpan.TextSpan!.Value.Length == 0) {
					if (line.BufferSpan.Contains(lineSpan.BufferSpan)) {
						var bounds = line.GetCharacterBounds(lineSpan.TextSpan.Value.Start);
						// It's just a point, so use zero width
						bounds = new VSTF.TextBounds(bounds.Leading, bounds.Top, 0, bounds.Height, bounds.TextTop, bounds.TextHeight);
						return new VSTF.TextBounds[] { bounds };
					}
					return Array.Empty<VSTF.TextBounds>();
				}
				else
					return line.GetNormalizedTextBounds(lineSpan);
			}
			else {
				var fullSpan = lineSpan.BufferSpan;
				if (fullSpan.Length == 0) {
					if (line.BufferSpan.Contains(fullSpan))
						return line.GetNormalizedTextBounds(fullSpan, lineSpan.SelectionFlags!.Value);
					return Array.Empty<VSTF.TextBounds>();
				}
				else
					return line.GetNormalizedTextBounds(lineSpan);
			}
		}

		Size PopupSize {
			get {
				var maxSize = HexPopupHelper.GetMaxSize(wpfHexView);
				content.Measure(maxSize);
				return new Size(Math.Min(content.DesiredSize.Width, maxSize.Width), Math.Min(content.DesiredSize.Height, maxSize.Height));
			}
		}

		Size ToScreenSize(Size size) => HexPopupHelper.TransformToDevice(wpfHexView, size);

		Rect WpfHexViewRectToScreenRect(Rect wpfHexViewRect) =>
			ToScreenRect(wpfHexViewRect.Translate(new Vector(-wpfHexView.ViewportLeft, -wpfHexView.ViewportTop)));

		Rect ToScreenRect(Rect wpfRect) => new Rect(ToScreenPoint(wpfRect.TopLeft), ToScreenPoint(wpfRect.BottomRight));
		Point ToScreenPoint(Point point) {
			var screenPoint = wpfHexView.VisualElement.PointToScreen(point);
			return new Point(screenPoint.X, screenPoint.Y);
		}

		public override Geometry? PositionAndDisplay(Geometry reservedSpace) {
			var spanBoundsTmp = GetVisualSpanBounds();
			if (spanBoundsTmp is null)
				return null;
			var spanBounds = WpfHexViewRectToScreenRect(spanBoundsTmp.Value);
			if (!popup.IsOpen)
				AttachContent();
			var desiredSize = ToScreenSize(PopupSize);

			var screenRect = HexPopupHelper.GetScreenRect(wpfHexView);

			Rect? popupRect = null;
			if ((style & VSTA.PopupStyles.PositionClosest) != 0) {
				foreach (var pos in GetValidPositions(screenRect, reservedSpace, desiredSize, spanBounds, style))
					popupRect = GetClosest(spanBounds, popupRect, pos, style);
			}
			else {
				foreach (var pos in GetValidPositions(screenRect, reservedSpace, desiredSize, spanBounds, style)) {
					popupRect = pos;
					break;
				}
			}

			if (popupRect is null)
				return null;
			var viewRelativeRect = HexPopupHelper.TransformFromDevice(wpfHexView, popupRect.Value);

			bool isOpen = popup.IsOpen;
			if (!isOpen)
				AddEvents();

			if (popupZoomLevel != wpfHexView.ZoomLevel) {
				HexPopupHelper.SetScaleTransform(wpfHexView, popupChild);
				popupZoomLevel = wpfHexView.ZoomLevel;
			}
			if (!isOpen)
				popup.IsVisible = true;
			popup.VerticalOffset = viewRelativeRect.Top;
			popup.HorizontalOffset = viewRelativeRect.Left;
			popup.IsOpen = true;

			return new RectangleGeometry(popupRect.Value);
		}

		Rect GetClosest(Rect spanBounds, Rect? rect, Rect candidate, VSTA.PopupStyles style) {
			if (rect is null)
				return candidate;
			double rectDist, candidateDist;
			if ((style & VSTA.PopupStyles.PositionLeftOrRight) != 0) {
				rectDist = GetHorizontalDistance(spanBounds, rect.Value);
				candidateDist = GetHorizontalDistance(spanBounds, candidate);
			}
			else {
				rectDist = GetVerticalDistance(spanBounds, rect.Value);
				candidateDist = GetVerticalDistance(spanBounds, candidate);
			}
			return rectDist <= candidateDist ? rect.Value : candidate;
		}

		double GetHorizontalDistance(Rect spanBounds, Rect rect) {
			double a = Math.Min(Math.Abs(rect.Left - spanBounds.Left), Math.Abs(rect.Right - spanBounds.Left));
			double b = Math.Min(Math.Abs(rect.Left - spanBounds.Right), Math.Abs(rect.Right - spanBounds.Right));
			return Math.Min(a, b);
		}

		double GetVerticalDistance(Rect spanBounds, Rect rect) {
			double a = Math.Min(Math.Abs(rect.Top - spanBounds.Top), Math.Abs(rect.Bottom - spanBounds.Top));
			double b = Math.Min(Math.Abs(rect.Top - spanBounds.Bottom), Math.Abs(rect.Bottom - spanBounds.Bottom));
			return Math.Min(a, b);
		}

		bool OverlapsReservedSpace(Geometry reservedSpace, Rect rect) {
			var rs = reservedSpace.Bounds;
			return rs.Left < rect.Right && rs.Right > rect.Left && rs.Top < rect.Bottom && rs.Bottom > rect.Top;
		}

		IEnumerable<Rect> GetValidPositions(Rect screenRect, Geometry reservedSpace, Size desiredSize, Rect spanBounds, VSTA.PopupStyles style) {
			var possiblePositions = new List<Rect>();
			possiblePositions.AddRange(GetPositions(screenRect, reservedSpace, desiredSize, spanBounds, style));
			possiblePositions.AddRange(GetPositions(screenRect, reservedSpace, desiredSize, spanBounds, style ^ VSTA.PopupStyles.PreferLeftOrTopPosition));
			bool isLeftRight = (style & VSTA.PopupStyles.PositionLeftOrRight) != 0;
			foreach (var pos in possiblePositions) {
				if (isLeftRight) {
					if (pos.Left >= screenRect.Left && pos.Right <= screenRect.Right)
						yield return pos;
				}
				else {
					if (pos.Top >= screenRect.Top && pos.Bottom <= screenRect.Bottom)
						yield return pos;
				}
			}
		}

		IEnumerable<Rect> GetPositions(Rect screenRect, Geometry reservedSpace, Size desiredSize, Rect spanBounds, VSTA.PopupStyles style) {
			var rect1 = GetPosition(screenRect, desiredSize, spanBounds, spanBounds, style);
			if (!OverlapsReservedSpace(reservedSpace, rect1))
				yield return rect1;

			var unionBounds = reservedSpace.Bounds.Union(spanBounds);
			if ((style & VSTA.PopupStyles.PositionLeftOrRight) != 0) {
				bool preferLeft = (style & VSTA.PopupStyles.PreferLeftOrTopPosition) != 0;
				var rect2 = preferLeft ?
						new Rect(unionBounds.Left - desiredSize.Width, spanBounds.Y, desiredSize.Width, desiredSize.Height) :
						new Rect(unionBounds.Right, spanBounds.Y, desiredSize.Width, desiredSize.Height);
				if (!OverlapsReservedSpace(reservedSpace, rect2))
					yield return rect2;
			}
			else {
				bool preferTop = (style & VSTA.PopupStyles.PreferLeftOrTopPosition) != 0;
				var rect2 = preferTop ?
						new Rect(spanBounds.X, unionBounds.Top - desiredSize.Height, desiredSize.Width, desiredSize.Height) :
						new Rect(spanBounds.X, unionBounds.Bottom, desiredSize.Width, desiredSize.Height);
				if (!OverlapsReservedSpace(reservedSpace, rect2))
					yield return rect2;
			}

			var rect3 = GetPosition(screenRect, desiredSize, spanBounds, unionBounds, style);
			if (!OverlapsReservedSpace(reservedSpace, rect3))
				yield return rect3;
		}

		Rect GetPosition(Rect screenRect, Size desiredSize, Rect spanBounds, Rect reservedBounds, VSTA.PopupStyles style) {
			Debug.Assert(reservedBounds.Union(spanBounds) == reservedBounds);
			double left, top;
			if ((style & VSTA.PopupStyles.PositionLeftOrRight) != 0) {
				bool preferLeft = (style & VSTA.PopupStyles.PreferLeftOrTopPosition) != 0;
				bool bottomJustify = (style & VSTA.PopupStyles.RightOrBottomJustify) != 0;
				top = bottomJustify ? spanBounds.Bottom - desiredSize.Height : reservedBounds.Top;
				left = preferLeft ? reservedBounds.Left - desiredSize.Width : reservedBounds.Right;
				if (top < screenRect.Top)
					top = screenRect.Top;
				else if (top + desiredSize.Height > screenRect.Bottom)
					top = screenRect.Bottom - desiredSize.Height;
			}
			else {
				bool preferTop = (style & VSTA.PopupStyles.PreferLeftOrTopPosition) != 0;
				bool rightJustify = (style & VSTA.PopupStyles.RightOrBottomJustify) != 0;
				top = preferTop ? reservedBounds.Top - desiredSize.Height : reservedBounds.Bottom;
				left = rightJustify ? spanBounds.Right - desiredSize.Width : reservedBounds.Left;
				if (left < screenRect.Left)
					left = screenRect.Left;
				else if (left + desiredSize.Width > screenRect.Right)
					left = screenRect.Right - desiredSize.Width;
			}
			return new Rect(left, top, desiredSize.Width, desiredSize.Height);
		}

		bool IsMouseOverSpan(PointerEventArgs e) {
			var rect = GetVisualSpanBounds();
			if (rect is null)
				return false;
			var point = e.GetPosition(wpfHexView.VisualElement) + new Point(wpfHexView.ViewportLeft, wpfHexView.ViewportTop);
			return rect.Value.Contains(point);
		}

		bool IsMouseOverValidLocation(PointerEventArgs e) {
			if (IsMouseOverSpan(e))
				return true;
			if ((style & VSTA.PopupStyles.DismissOnMouseLeaveTextOrContent) != 0)
				return content.IsPointerOver;
			return false;
		}

		void Content_PointerExited(object? sender, PointerEventArgs e) {
			if (!popup.IsOpen)
				return;
			if (!IsMouseOverValidLocation(e))
				spaceReservationManager.RemoveAgent(this);
		}

		void VisualElement_PreviewPointerMoved(object? sender, PointerEventArgs e) {
			if (!popup.IsOpen)
				return;
			if (!IsMouseOverValidLocation(e))
				spaceReservationManager.RemoveAgent(this);
		}

		void WpfHexView_LostAggregateFocus(object? sender, EventArgs e) => spaceReservationManager.RemoveAgent(this);
		void Window_PositionChanged(object? sender, PixelPointEventArgs e) => spaceReservationManager.RemoveAgent(this);
		void Content_SizeChanged(object? sender, SizeChangedEventArgs e) => wpfHexView.QueueSpaceReservationStackRefresh();

		void AddEvents() {
			wpfHexView.LostAggregateFocus += WpfHexView_LostAggregateFocus;
			content.SizeChanged += Content_SizeChanged;
			if (TopLevel.GetTopLevel(wpfHexView.VisualElement) is Window window)
				window.PositionChanged += Window_PositionChanged;
			content.GotFocus += Content_GotFocus;
			content.LostFocus += Content_LostFocus;
			if ((style & (VSTA.PopupStyles.DismissOnMouseLeaveText | VSTA.PopupStyles.DismissOnMouseLeaveTextOrContent)) != 0) {
				wpfHexView.VisualElement.AddHandler(InputElement.PointerMovedEvent, VisualElement_PreviewPointerMoved, RoutingStrategies.Tunnel, true);
				if ((style & VSTA.PopupStyles.DismissOnMouseLeaveTextOrContent) != 0)
					content.AddHandler(InputElement.PointerExitedEvent, Content_PointerExited, RoutingStrategies.Direct, true);
			}
		}

		void RemoveEvents() {
			wpfHexView.LostAggregateFocus -= WpfHexView_LostAggregateFocus;
			content.SizeChanged -= Content_SizeChanged;
			if (TopLevel.GetTopLevel(wpfHexView.VisualElement) is Window window)
				window.PositionChanged -= Window_PositionChanged;
			content.GotFocus -= Content_GotFocus;
			content.LostFocus -= Content_LostFocus;
			wpfHexView.VisualElement.RemoveHandler(InputElement.PointerMovedEvent, VisualElement_PreviewPointerMoved);
			content.RemoveHandler(InputElement.PointerExitedEvent, Content_PointerExited);
		}

		public override void Hide() {
			popup.Child = null;
			popupChild.Child = null;
			popup.IsVisible = false;
			popup.IsOpen = false;
			((ISetLogicalParent)popup).SetParent(null);
			RemoveEvents();
		}
	}
}
