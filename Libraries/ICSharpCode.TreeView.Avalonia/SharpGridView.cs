// Copyright (c) AlphaSierraPapa for the SharpDevelop Team (for details please see \doc\copyright.txt)
// This code is distributed under the GNU LGPL (for details please see \doc\license.txt)

using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;

namespace ICSharpCode.TreeView
{
	/// <summary>
	/// A tree whose rows have columns: the nodes of <see cref="Root"/> are shown as <see cref="TableView"/> rows. A cell
	/// template shows the indent, the expander and the icon with a <see cref="SharpTreeNodeView"/>. Its keys, selection
	/// and type-ahead search are <see cref="SharpTreeView"/>'s; it doesn't accept drops. It uses the
	/// <see cref="TableView"/> control theme; its rows (<see cref="SharpGridViewItem"/>) have their own.
	/// </summary>
	public class SharpGridView : TableView, ISharpTreeView
	{
		static SharpGridView()
		{
			// Focusable, so the tree takes focus when it has no selected row
			FocusableProperty.OverrideDefaultValue<SharpGridView>(true);
			SelectionModeProperty.OverrideDefaultValue<SharpGridView>(SelectionMode.Multiple);
			IsTextSearchEnabledProperty.OverrideDefaultValue<SharpGridView>(true);
			// The view stays where it is when rows are inserted or removed above the selection
			AutoScrollToSelectedItemProperty.OverrideDefaultValue<SharpGridView>(false);

			SelectionChangedEvent.AddClassHandler<SharpGridView>((x, e) => x.helper.OnSelectionChanged(e));
		}

		public SharpGridView()
		{
			helper = new SharpTreeViewHelper(this, this);
		}

		protected override Type StyleKeyOverride => typeof(TableView);

		public static readonly StyledProperty<bool> CanDragAndDropProperty =
			SharpTreeView.CanDragAndDropProperty.AddOwner<SharpGridView>();

		public bool CanDragAndDrop {
			get { return GetValue(CanDragAndDropProperty); }
			set { SetValue(CanDragAndDropProperty, value); }
		}

		public static readonly StyledProperty<SharpTreeNode> RootProperty =
			SharpTreeView.RootProperty.AddOwner<SharpGridView>();

		public SharpTreeNode Root
		{
			get { return GetValue(RootProperty); }
			set { SetValue(RootProperty, value); }
		}

		public static readonly StyledProperty<bool> ShowRootProperty =
			SharpTreeView.ShowRootProperty.AddOwner<SharpGridView>();

		public bool ShowRoot
		{
			get { return GetValue(ShowRootProperty); }
			set { SetValue(ShowRootProperty, value); }
		}

		public static readonly StyledProperty<bool> ShowRootExpanderProperty =
			SharpTreeView.ShowRootExpanderProperty.AddOwner<SharpGridView>();

		public bool ShowRootExpander
		{
			get { return GetValue(ShowRootExpanderProperty); }
			set { SetValue(ShowRootExpanderProperty, value); }
		}

		public static readonly StyledProperty<bool> ShowLinesProperty =
			SharpTreeView.ShowLinesProperty.AddOwner<SharpGridView>();

		public bool ShowLines
		{
			get { return GetValue(ShowLinesProperty); }
			set { SetValue(ShowLinesProperty, value); }
		}

		public static readonly StyledProperty<bool> IsTextSearchCaseSensitiveProperty =
			SharpTreeView.IsTextSearchCaseSensitiveProperty.AddOwner<SharpGridView>();

		/// <summary>
		/// Gets or sets whether type-ahead search compares case.
		/// </summary>
		public bool IsTextSearchCaseSensitive
		{
			get { return GetValue(IsTextSearchCaseSensitiveProperty); }
			set { SetValue(IsTextSearchCaseSensitiveProperty, value); }
		}

		protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
		{
			base.OnPropertyChanged(change);
			if (change.Property == RootProperty ||
			    change.Property == ShowRootProperty ||
			    change.Property == ShowRootExpanderProperty) {
				helper.Reload();
			}
		}

		readonly SharpTreeViewHelper helper;

		SharpTreeViewHelper ISharpTreeView.Helper => helper;

		void ISharpTreeView.UpdateSelection(int index, bool select, bool rangeModifier, bool toggleModifier) =>
			UpdateSelection(index, select, rangeModifier, toggleModifier);

		public IDisposable LockUpdates() => helper.LockUpdates();

		protected override Control CreateContainerForItemOverride(object item, int index, object recycleKey)
		{
			return new SharpGridViewItem();
		}

		protected override bool NeedsContainerOverride(object item, int index, out object recycleKey)
		{
			return NeedsContainer<SharpGridViewItem>(item, out recycleKey);
		}

		protected override void PrepareContainerForItemOverride(Control container, object item, int index)
		{
			base.PrepareContainerForItemOverride(container, item, index);
			((SharpGridViewItem)container).ParentTreeView = this;
		}

		protected override void ClearContainerForItemOverride(Control container)
		{
			// Null, not cleared: a cleared row would inherit the tree's data context, which the cell templates' bindings
			// (typed to a node) can't use. It also has to happen before TableView clears the cells: it clears a cell's
			// template before its content, so in between the cell would build a data template for the node it still shows.
			container.DataContext = null;
			base.ClearContainerForItemOverride(container);
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			helper.OnKeyDown(e);
			if (!e.Handled)
				base.OnKeyDown(e);
		}

		protected override bool ShouldTriggerSelection(Visual selectable, KeyEventArgs eventArgs) =>
			helper.ShouldTriggerSelection(selectable, eventArgs) && base.ShouldTriggerSelection(selectable, eventArgs);

		protected override bool ShouldTriggerSelection(Visual selectable, PointerEventArgs eventArgs) =>
			helper.ShouldTriggerSelection(selectable, eventArgs) && base.ShouldTriggerSelection(selectable, eventArgs);

		protected override void OnTextInput(TextInputEventArgs e)
		{
			helper.OnTextInput(e);
			// The base class would only run its own prefix search, also for text typed into controls inside a row.
		}

		/// <summary>
		/// Scrolls the specified node in view and sets keyboard focus on it.
		/// </summary>
		public void FocusNode(SharpTreeNode node) => helper.FocusNode(node);

		public void ScrollIntoView(SharpTreeNode node) => helper.ScrollIntoView(node);

		/// <summary>
		/// Gets the selected items which do not have any of their ancestors selected.
		/// </summary>
		public IEnumerable<SharpTreeNode> GetTopLevelSelection() => helper.GetTopLevelSelection();

		public void SetSelectedNodes(IEnumerable<SharpTreeNode> nodes) => helper.SetSelectedNodes(nodes);
	}

	/// <summary>
	/// A row of a <see cref="SharpGridView"/>
	/// </summary>
	public class SharpGridViewItem : TableViewRow, ISharpTreeViewItem
	{
		public SharpGridViewItem()
		{
			helper = new SharpTreeViewItemHelper(this, this);
		}

		readonly SharpTreeViewItemHelper helper;

		SharpTreeViewItemHelper ISharpTreeViewItem.Helper => helper;

		public SharpTreeNode Node
		{
			get { return DataContext as SharpTreeNode; }
		}

		public SharpTreeNodeView NodeView
		{
			get { return helper.NodeView; }
		}

		public SharpGridView ParentTreeView { get; internal set; }

		ISharpTreeView ISharpTreeViewItem.ParentTreeView => ParentTreeView;

		protected override void OnKeyDown(KeyEventArgs e)
		{
			helper.OnKeyDown(e);
			if (!e.Handled)
				base.OnKeyDown(e);
		}

		protected override AutomationPeer OnCreateAutomationPeer() => new SharpTreeViewItemAutomationPeer(this);

		protected override void OnPointerPressed(PointerPressedEventArgs e)
		{
			if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) {
				base.OnPointerPressed(e);
				return;
			}

			helper.OnLeftButtonPressing();
			base.OnPointerPressed(e);
			helper.OnLeftButtonPressed(e);
		}

		protected override async void OnPointerMoved(PointerEventArgs e)
		{
			base.OnPointerMoved(e);
			await helper.OnPointerMovedAsync(e);
		}

		protected override void OnPointerReleased(PointerReleasedEventArgs e)
		{
			base.OnPointerReleased(e);
			helper.OnPointerReleased(e);
		}

		protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
		{
			base.OnPointerCaptureLost(e);
			helper.OnPointerCaptureLost();
		}
	}
}
