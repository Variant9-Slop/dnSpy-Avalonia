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
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.VisualTree;

namespace dnSpy.Contracts.Controls {
	/// <summary>
	/// The list control with columns used by dnSpy and its extensions. It adds the parts of WPF's
	/// <c>ListView</c> + <c>GridView</c> behaviour that <see cref="TableView"/> doesn't have:
	/// <list type="bullet">
	/// <item>Enter isn't used to select the focused row, so commands bound to Enter get it.</item>
	/// <item>A key isn't used to select the focused row if a key binding of the list
	/// (<see cref="ControlCommands.AddKey(Control, System.Windows.Input.ICommand, KeyModifiers, Key)"/>) matches it and its
	/// command can execute (eg. Space), so the command gets it.</item>
	/// <item>PageUp and PageDown move the focus and the selection a page at a time.</item>
	/// <item>Left and Right scroll horizontally and never change the selection.</item>
	/// <item>Arrow keys that a <see cref="TextBox"/> in a row doesn't use don't change the selection or scroll.</item>
	/// <item>Columns whose <see cref="TableViewColumn.Width"/> is <see cref="GridLength.Auto"/> fit their content: the header
	/// and the rows shown when the column is first laid out. Double-clicking a column's resize gripper fits it again.</item>
	/// <item>Columns can be reordered by dragging their headers unless <see cref="AllowsColumnReorder"/> is false. A reordered
	/// column is moved in <see cref="TableView.Columns"/>, which raises a <c>Move</c> collection change.</item>
	/// <item>When the row with the keyboard focus is removed, the list gets the focus, so its key bindings keep working.</item>
	/// <item>The list is focusable, and it doesn't scroll to the selected row when rows are added or removed
	/// (<see cref="SelectingItemsControl.AutoScrollToSelectedItem"/> defaults to false).</item>
	/// </list>
	/// </summary>
	public class DsTableView : TableView {
		/// <summary>
		/// Defines the <see cref="AllowsColumnReorder"/> property
		/// </summary>
		public static readonly StyledProperty<bool> AllowsColumnReorderProperty =
			AvaloniaProperty.Register<DsTableView, bool>(nameof(AllowsColumnReorder), true);

		/// <summary>
		/// Defines the <see cref="ColumnReorderIndicatorBrush"/> property
		/// </summary>
		public static readonly StyledProperty<IBrush?> ColumnReorderIndicatorBrushProperty =
			AvaloniaProperty.Register<DsTableView, IBrush?>(nameof(ColumnReorderIndicatorBrush), new ImmutableSolidColorBrush(Color.FromRgb(0x00, 0x00, 0x80)));

		/// <summary>
		/// Defines the <see cref="ColumnReorderHeaderOverlayBrush"/> property
		/// </summary>
		public static readonly StyledProperty<IBrush?> ColumnReorderHeaderOverlayBrushProperty =
			AvaloniaProperty.Register<DsTableView, IBrush?>(nameof(ColumnReorderHeaderOverlayBrush));

		/// <summary>
		/// Gets/sets whether the user can reorder columns by dragging their headers. The default is true.
		/// </summary>
		public bool AllowsColumnReorder {
			get => GetValue(AllowsColumnReorderProperty);
			set => SetValue(AllowsColumnReorderProperty, value);
		}

		/// <summary>
		/// Gets/sets the brush of the line that shows where a dragged column header will be dropped
		/// </summary>
		public IBrush? ColumnReorderIndicatorBrush {
			get => GetValue(ColumnReorderIndicatorBrushProperty);
			set => SetValue(ColumnReorderIndicatorBrushProperty, value);
		}

		/// <summary>
		/// Gets/sets the brush drawn over the image of a dragged column header
		/// </summary>
		public IBrush? ColumnReorderHeaderOverlayBrush {
			get => GetValue(ColumnReorderHeaderOverlayBrushProperty);
			set => SetValue(ColumnReorderHeaderOverlayBrushProperty, value);
		}

		/// <inheritdoc/>
		protected override Type StyleKeyOverride => typeof(TableView);

		static DsTableView() {
			// The list itself can have the keyboard focus, eg. when it has no rows
			FocusableProperty.OverrideDefaultValue<DsTableView>(true);
			// The view stays where it is when rows are inserted or removed above the selected row
			AutoScrollToSelectedItemProperty.OverrideDefaultValue<DsTableView>(false);
			TableViewColumn.WidthProperty.Changed.AddClassHandler<TableViewColumn>((column, e) => (column.TableView as DsTableView)?.OnColumnWidthChanged(column));
			TableViewColumn.TableViewProperty.Changed.AddClassHandler<TableViewColumn>((column, e) => (e.NewValue as DsTableView)?.OnColumnAttached(column));
		}

		/// <summary>
		/// Constructor
		/// </summary>
		public DsTableView() {
			AddHandler(PointerPressedEvent, OnPointerPressedAnySource, RoutingStrategies.Bubble, handledEventsToo: true);
			AddHandler(PointerMovedEvent, OnPointerMovedAnySource, RoutingStrategies.Bubble, handledEventsToo: true);
			AddHandler(PointerReleasedEvent, OnPointerReleasedAnySource, RoutingStrategies.Bubble, handledEventsToo: true);
		}

		/// <inheritdoc/>
		protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new DsTableViewRow(this);

		/// <inheritdoc/>
		protected override void ClearContainerForItemOverride(Control element) {
			// TableView clears a cell's template before its content, so in between the cell would build a data template
			// for the item it still shows (e.g. a type-keyed template in the app's data templates)
			element.DataContext = null;
			base.ClearContainerForItemOverride(element);
			// A removed row that has the keyboard focus would take it out of the window; the list keeps it instead
			if (element.IsKeyboardFocusWithin)
				Focus();
		}

		/// <inheritdoc/>
		protected override bool ShouldTriggerSelection(Visual selectable, KeyEventArgs eventArgs) =>
			eventArgs.Key != Key.Enter && base.ShouldTriggerSelection(selectable, eventArgs) && !ControlCommands.CanExecuteKey(this, eventArgs);

		ItemsPresenter? itemsPresenter;

		/// <inheritdoc/>
		protected override void OnApplyTemplate(TemplateAppliedEventArgs e) {
			base.OnApplyTemplate(e);
			itemsPresenter?.RemoveHandler(KeyDownEvent, ItemsPresenter_KeyDown);
			itemsPresenter = e.NameScope.Find<ItemsPresenter>("PART_ItemsPresenter");
			itemsPresenter?.AddHandler(KeyDownEvent, ItemsPresenter_KeyDown);
		}

		// Keys from the rows reach the template's ScrollViewer before this control, and it would scroll a page
		void ItemsPresenter_KeyDown(object? sender, KeyEventArgs e) => HandlePageKey(e);

		void HandlePageKey(KeyEventArgs e) {
			if (!e.Handled && (e.Key == Key.PageUp || e.Key == Key.PageDown) && (e.KeyModifiers & KeyModifiers.Alt) == 0) {
				NavigateByPage(e.Key == Key.PageDown, e);
				e.Handled = true;
			}
		}

		/// <inheritdoc/>
		protected override void OnKeyDown(KeyEventArgs e) {
			HandlePageKey(e);

			// A text box in a row passes on the arrow keys it doesn't use (eg. Up, or Right at the end of its text).
			// They don't move the selection or scroll, so the text box keeps the focus.
			if (IsArrowKey(e.Key) && e.Source is TextBox textBox && textBox.FindAncestorOfType<TableViewRow>() is TableViewRow row &&
				ItemsControlFromItemContainer(row) == this)
				return;

			if (!e.Handled && (e.Key == Key.Left || e.Key == Key.Right) && (e.KeyModifiers & KeyModifiers.Alt) == 0) {
				// The rows are stacked vertically, so there's no row to the left or right. ListBox would select the
				// focused row again.
				if (Scroll is ScrollViewer scrollViewer) {
					if (e.Key == Key.Left && scrollViewer.Offset.X > 0) {
						scrollViewer.LineLeft();
						e.Handled = true;
					}
					else if (e.Key == Key.Right && scrollViewer.Offset.X < scrollViewer.Extent.Width - scrollViewer.Viewport.Width) {
						scrollViewer.LineRight();
						e.Handled = true;
					}
				}
				return;
			}

			base.OnKeyDown(e);
		}

		static bool IsArrowKey(Key key) => key == Key.Left || key == Key.Right || key == Key.Up || key == Key.Down;

		void NavigateByPage(bool down, KeyEventArgs e) {
			if (Scroll is not ScrollViewer scrollViewer || ItemsPanelRoot?.FindAncestorOfType<ScrollContentPresenter>() is not ScrollContentPresenter viewport)
				return;

			var startContainer = GetContainerFromEventSource(TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement());
			var startIndex = startContainer is null ? -1 : IndexFromContainer(startContainer);
			if (startIndex >= 0) {
				ScrollIntoView(startIndex);
				UpdateLayout();
			}

			var targetIndex = GetEdgeRowIndex(viewport, down);
			if (startIndex >= 0 && targetIndex == startIndex && ContainerFromIndex(startIndex) is Control start &&
				start.TranslatePoint(default, viewport) is Point startPos) {
				// Already on the last (first) row of the page: scroll the next page into view, starting after
				// (ending before) the focused row.
				var oldOffset = scrollViewer.Offset;
				var delta = down ? startPos.Y + start.Bounds.Height : startPos.Y - viewport.Bounds.Height;
				scrollViewer.Offset = new Vector(oldOffset.X, oldOffset.Y + delta);
				UpdateLayout();
				if (scrollViewer.Offset != oldOffset)
					targetIndex = GetEdgeRowIndex(viewport, down);
			}

			if (targetIndex < 0 || ContainerFromIndex(targetIndex) is not Control target)
				return;

			bool range = ItemSelectionEventTriggers.HasRangeSelectionModifier(this, e);
			bool toggle = ItemSelectionEventTriggers.HasToggleSelectionModifier(this, e);
			if (!SelectionMode.HasFlag(SelectionMode.Toggle)) {
				if (range && SelectionMode.HasFlag(SelectionMode.Multiple))
					UpdateSelection(targetIndex, select: true, rangeModifier: true, toggleModifier: toggle);
				else if (!toggle)
					UpdateSelection(targetIndex);
			}
			target.Focus(NavigationMethod.Directional, e.KeyModifiers);
		}

		// Index of the last (first) row that is completely inside the viewport, or of the last (first) partially
		// visible row if no row fits completely
		int GetEdgeRowIndex(ScrollContentPresenter viewport, bool last) {
			const double epsilon = 0.5;
			int fullIndex = -1, partialIndex = -1;
			var height = viewport.Bounds.Height;
			foreach (var container in GetRealizedContainers()) {
				if (!container.IsVisible || container.TranslatePoint(default, viewport) is not Point pos)
					continue;
				int index = IndexFromContainer(container);
				if (index < 0)
					continue;
				double top = pos.Y, bottom = pos.Y + container.Bounds.Height;
				if (top >= -epsilon && bottom <= height + epsilon)
					fullIndex = Better(fullIndex, index);
				else if (bottom > epsilon && top < height - epsilon)
					partialIndex = Better(partialIndex, index);
			}
			return fullIndex >= 0 ? fullIndex : partialIndex;

			int Better(int current, int index) => current < 0 || (last ? index > current : index < current) ? index : current;
		}

		// Auto width columns. A column starts measuring when its Width is set to Auto. Its width is the widest of its
		// header and of the cells of the rows measured until the end of the first layout pass that measured rows,
		// and is then kept as a pixel width. Setting Width to anything else stops the measuring.

		enum AutoWidthState {
			None,
			// Width is Auto, header not measured yet
			Init,
			// The header was measured, no rows yet
			Headered,
			// Rows were measured; the width is final
			Data,
		}

		sealed class AutoWidthInfo {
			public AutoWidthState State;
			public double DesiredWidth;
			public bool MeasuredRows;
		}

		static readonly ConditionalWeakTable<TableViewColumn, AutoWidthInfo> autoWidthInfos = new ConditionalWeakTable<TableViewColumn, AutoWidthInfo>();
		bool settingAutoWidth;
		bool layoutUpdatedHooked;

		static AutoWidthInfo GetAutoWidthInfo(TableViewColumn column) => autoWidthInfos.GetValue(column, _ => new AutoWidthInfo());

		static bool IsMeasuring(AutoWidthInfo info) => info.State == AutoWidthState.Init || info.State == AutoWidthState.Headered;

		void OnColumnAttached(TableViewColumn column) {
			// A column keeps its state when it's moved in Columns (removed and inserted again)
			if (GetAutoWidthInfo(column).State == AutoWidthState.None && column.Width.IsAuto)
				StartAutoWidth(column);
		}

		void OnColumnWidthChanged(TableViewColumn column) {
			if (settingAutoWidth)
				return;
			if (column.Width.IsAuto)
				StartAutoWidth(column);
			else
				GetAutoWidthInfo(column).State = AutoWidthState.None;
		}

		void StartAutoWidth(TableViewColumn column) {
			var info = GetAutoWidthInfo(column);
			info.State = AutoWidthState.Init;
			info.DesiredWidth = 0;
			info.MeasuredRows = false;
			InvalidateMeasure();
			foreach (var row in GetRealizedContainers())
				row.InvalidateMeasure();
			if (!layoutUpdatedHooked) {
				layoutUpdatedHooked = true;
				LayoutUpdated += DsTableView_LayoutUpdated;
			}
		}

		void DsTableView_LayoutUpdated(object? sender, EventArgs e) {
			bool measuring = false;
			foreach (var column in Columns) {
				var info = GetAutoWidthInfo(column);
				if (info.MeasuredRows) {
					info.MeasuredRows = false;
					if (IsMeasuring(info))
						info.State = AutoWidthState.Data;
				}
				measuring |= IsMeasuring(info);
			}
			if (!measuring) {
				layoutUpdatedHooked = false;
				LayoutUpdated -= DsTableView_LayoutUpdated;
			}
		}

		/// <inheritdoc/>
		protected override Size MeasureOverride(Size availableSize) {
			var size = base.MeasureOverride(availableSize);
			if (layoutUpdatedHooked)
				MeasureAutoWidthHeaders();
			return size;
		}

		void MeasureAutoWidthHeaders() {
			var headersPresenter = this.FindDescendantOfType<TableViewColumnHeadersPresenter>();
			if (headersPresenter is null)
				return;
			foreach (var child in headersPresenter.Children) {
				if (child is not TableViewColumnHeader { Column: { IsVisible: true } column } header)
					continue;
				var info = GetAutoWidthInfo(column);
				if (info.State != AutoWidthState.Init)
					continue;
				EnsureAutoWidth(column, info, MeasureNaturalWidth(header));
				info.State = AutoWidthState.Headered;
			}
		}

		void OnRowMeasured(TableViewRow row) {
			if (!layoutUpdatedHooked)
				return;
			foreach (var child in row.GetLogicalChildren()) {
				if (child is not TableViewCell { Column: { IsVisible: true } column } cell)
					continue;
				var info = GetAutoWidthInfo(column);
				if (!IsMeasuring(info))
					continue;
				EnsureAutoWidth(column, info, MeasureNaturalWidth(cell));
				info.MeasuredRows = true;
			}
		}

		// Measures the control without a width limit. Its parent sees the changed desired size and measures it
		// again with the column's width.
		static double MeasureNaturalWidth(Layoutable control) {
			control.Measure(Size.Infinity);
			return control.DesiredSize.Width;
		}

		void EnsureAutoWidth(TableViewColumn column, AutoWidthInfo info, double width) {
			if (width > info.DesiredWidth)
				info.DesiredWidth = width;
			var newWidth = new GridLength(info.DesiredWidth, GridUnitType.Pixel);
			if (column.Width == newWidth)
				return;
			settingAutoWidth = true;
			try {
				column.Width = newWidth;
			}
			finally {
				settingAutoWidth = false;
			}
		}

		// A double-click on a header's gripper (its PART_Resizer thumb) fits the column to its content again. A press
		// anywhere else on a header prepares a column reorder.

		void OnPointerPressedAnySource(object? sender, PointerPressedEventArgs e) {
			if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
				return;
			var header = (e.Source as Visual)?.FindAncestorOfType<TableViewColumnHeader>(includeSelf: true);
			if (header?.Column is not TableViewColumn column || column.TableView != this)
				return;

			if (IsInResizer(e.Source as Visual, header)) {
				if (e.ClickCount == 2) {
					column.Width = GridLength.Auto;
					e.Handled = true;
				}
				return;
			}

			if (AllowsColumnReorder && header.GetVisualParent() is TableViewColumnHeadersPresenter headersPresenter) {
				PrepareHeaderDrag(header, e.GetPosition(headersPresenter), e.GetPosition(header), Columns.IndexOf(column));
				// Headers aren't focusable: the focus goes to the list's anchor row
				if (!IsKeyboardFocusWithin)
					ContainerFromIndex(Selection.AnchorIndex)?.Focus(NavigationMethod.Pointer);
			}
		}

		static bool IsInResizer(Visual? source, TableViewColumnHeader header) {
			for (var visual = source; visual is not null && visual != header; visual = visual.GetVisualParent()) {
				if (visual is Thumb { Name: "PART_Resizer" } thumb && thumb.TemplatedParent == header)
					return true;
			}
			return false;
		}

		// Column reordering. Pressing a header prepares a drag, which starts once the pointer has moved more than
		// HeaderDragThreshold horizontally. While dragging, an adorner over the headers shows the dragged header
		// (following the pointer horizontally) and a line where it would be dropped, as long as the pointer stays within
		// two header heights above and below the header row. Releasing the button there moves the column; releasing
		// it elsewhere, Escape and losing the pointer capture cancel the drag.

		const double HeaderDragThreshold = 4;
		const double FloatingHeaderOpacity = 0.4082;
		const double FloatingHeaderOverlayOpacity = 0.4697;
		const double DropIndicatorWidth = 2;

		TableViewColumnHeader? dragHeader;
		TableViewColumnHeadersPresenter? dragHeadersPresenter;
		bool prepareHeaderDrag, isDraggingHeader;
		Point dragStartPos, dragCurrentPos, dragHeaderOffset;
		int dragStartIndex, dragDestIndex;
		IPointer? dragPointer;
		TopLevel? dragKeyTarget;
		Canvas? dragAdorner;
		Border? floatingHeader, dropIndicator;

		void PrepareHeaderDrag(TableViewColumnHeader header, Point pos, Point headerOffset, int? startIndex) {
			dragHeader = header;
			dragHeadersPresenter = header.GetVisualParent() as TableViewColumnHeadersPresenter;
			prepareHeaderDrag = true;
			isDraggingHeader = false;
			dragStartPos = pos;
			dragHeaderOffset = headerOffset;
			if (startIndex is int index)
				dragStartIndex = index;
		}

		void OnPointerMovedAnySource(object? sender, PointerEventArgs e) {
			if (!prepareHeaderDrag || dragHeadersPresenter is null || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
				return;
			dragCurrentPos = e.GetPosition(dragHeadersPresenter);
			dragDestIndex = FindDropIndex(dragCurrentPos.X);
			if (!isDraggingHeader) {
				if (Math.Abs(dragCurrentPos.X - dragStartPos.X) > HeaderDragThreshold)
					StartHeaderDrag(e.Pointer);
			}
			else
				UpdateDragAdorner();
		}

		void OnPointerReleasedAnySource(object? sender, PointerReleasedEventArgs e) {
			if (e.InitialPressMouseButton != MouseButton.Left)
				return;
			prepareHeaderDrag = false;
			if (isDraggingHeader)
				FinishHeaderDrag(cancel: false, releaseCapture: true);
			else if (dragPointer is not null)
				ReleaseDragCapture();
		}

		/// <inheritdoc/>
		protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e) {
			base.OnPointerCaptureLost(e);
			if (e.Pointer != dragPointer)
				return;
			dragPointer = null;
			if (isDraggingHeader)
				FinishHeaderDrag(cancel: true, releaseCapture: false);
			prepareHeaderDrag = false;
		}

		void StartHeaderDrag(IPointer pointer) {
			if (dragHeader is null || dragHeadersPresenter is null)
				return;
			dragStartPos = dragCurrentPos;
			isDraggingHeader = true;
			// Taking the capture from the header's content means it won't see the button release, so a header click
			// (sorting) doesn't happen
			if (pointer.Captured != this) {
				dragPointer = pointer;
				pointer.Capture(this);
			}
			CreateDragAdorner(dragHeader, dragHeadersPresenter);
			if (dragKeyTarget is null && TopLevel.GetTopLevel(this) is TopLevel topLevel) {
				dragKeyTarget = topLevel;
				topLevel.AddHandler(KeyDownEvent, DragKeyTarget_KeyDown);
			}
		}

		// The focus can be anywhere while a header is dragged
		void DragKeyTarget_KeyDown(object? sender, KeyEventArgs e) {
			if (e.Key == Key.Escape && isDraggingHeader && dragHeader is not null) {
				// Cancel the move but keep the button pressed: moving past the threshold again starts a new drag
				var header = dragHeader;
				FinishHeaderDrag(cancel: true, releaseCapture: false);
				PrepareHeaderDrag(header, dragCurrentPos, dragHeaderOffset, null);
			}
		}

		void FinishHeaderDrag(bool cancel, bool releaseCapture) {
			prepareHeaderDrag = false;
			isDraggingHeader = false;
			RemoveDragAdorner();
			dragKeyTarget?.RemoveHandler(KeyDownEvent, DragKeyTarget_KeyDown);
			dragKeyTarget = null;
			if (releaseCapture)
				ReleaseDragCapture();
			if (!cancel && dragHeader is not null && IsInDropArea(dragCurrentPos.Y, dragHeader.Bounds.Height)) {
				int newIndex = dragStartIndex >= dragDestIndex ? dragDestIndex : dragDestIndex - 1;
				if (newIndex != dragStartIndex && (uint)dragStartIndex < (uint)Columns.Count && (uint)newIndex < (uint)Columns.Count)
					Columns.Move(dragStartIndex, newIndex);
			}
		}

		void ReleaseDragCapture() {
			var pointer = dragPointer;
			dragPointer = null;
			if (pointer?.Captured == this)
				pointer.Capture(null);
		}

		static bool IsInDropArea(double y, double headerHeight) => -2 * headerHeight <= y && y <= 3 * headerHeight;

		// Index in Columns where the dragged column would be inserted, before it's removed from its old index
		int FindDropIndex(double x) {
			if (x < 0)
				return 0;
			var headers = dragHeadersPresenter?.Children;
			if (headers is null)
				return Columns.Count;
			for (int i = 0; i < headers.Count && i < Columns.Count; i++) {
				if (!Columns[i].IsVisible)
					continue;
				var bounds = headers[i].Bounds;
				if (x >= bounds.Left && x <= bounds.Right)
					return x >= (bounds.Left + bounds.Right) / 2 ? i + 1 : i;
			}
			return Columns.Count;
		}

		double GetDropIndicatorX(int index) {
			var headers = dragHeadersPresenter?.Children;
			if (headers is null)
				return 0;
			if (index < headers.Count)
				return headers[index].Bounds.Left;
			for (int i = headers.Count - 1; i >= 0; i--) {
				if (i < Columns.Count && Columns[i].IsVisible)
					return headers[i].Bounds.Right;
			}
			return 0;
		}

		void CreateDragAdorner(TableViewColumnHeader header, TableViewColumnHeadersPresenter headersPresenter) {
			RemoveDragAdorner();
			floatingHeader = new Border {
				Width = header.Bounds.Width,
				Height = header.Bounds.Height,
				Opacity = FloatingHeaderOpacity,
				IsVisible = false,
				Background = new VisualBrush(header) {
					Stretch = Stretch.None,
					AlignmentX = AlignmentX.Left,
					AlignmentY = AlignmentY.Top,
				},
				Child = new Border {
					Background = ColumnReorderHeaderOverlayBrush,
					Opacity = FloatingHeaderOverlayOpacity,
				},
			};
			dropIndicator = new Border {
				Width = DropIndicatorWidth,
				Height = headersPresenter.Bounds.Height,
				Background = ColumnReorderIndicatorBrush,
				IsVisible = false,
			};
			dragAdorner = new Canvas {
				IsHitTestVisible = false,
				Children = { floatingHeader, dropIndicator },
			};
			AdornerLayer.SetAdorner(headersPresenter, dragAdorner);
		}

		void UpdateDragAdorner() {
			if (floatingHeader is null || dropIndicator is null || dragHeader is null)
				return;
			bool visible = IsInDropArea(dragCurrentPos.Y, floatingHeader.Height);
			floatingHeader.IsVisible = visible;
			dropIndicator.IsVisible = visible;
			Canvas.SetLeft(floatingHeader, dragCurrentPos.X - dragHeaderOffset.X);
			Canvas.SetTop(floatingHeader, 0);
			Canvas.SetLeft(dropIndicator, GetDropIndicatorX(dragDestIndex));
			Canvas.SetTop(dropIndicator, 0);
		}

		void RemoveDragAdorner() {
			if (dragAdorner is not null && dragHeadersPresenter is not null && AdornerLayer.GetAdorner(dragHeadersPresenter) == dragAdorner)
				AdornerLayer.SetAdorner(dragHeadersPresenter, null);
			dragAdorner = null;
			floatingHeader = null;
			dropIndicator = null;
		}

		sealed class DsTableViewRow : TableViewRow {
			readonly DsTableView owner;

			protected override Type StyleKeyOverride => typeof(TableViewRow);

			public DsTableViewRow(DsTableView owner) => this.owner = owner;

			protected override Size MeasureOverride(Size availableSize) {
				var size = base.MeasureOverride(availableSize);
				owner.OnRowMeasured(this);
				return size;
			}
		}
	}
}
