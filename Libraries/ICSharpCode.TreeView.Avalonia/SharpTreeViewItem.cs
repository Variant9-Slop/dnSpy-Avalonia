// Copyright (c) AlphaSierraPapa for the SharpDevelop Team (for details please see \doc\copyright.txt)
// This code is distributed under the GNU LGPL (for details please see \doc\license.txt)

using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace ICSharpCode.TreeView
{
	/// <summary>
	/// A row that shows a <see cref="SharpTreeNode"/>: a <see cref="SharpTreeViewItem"/>, or a
	/// <see cref="SharpGridViewItem"/> in a <see cref="SharpGridView"/>. Its <see cref="SharpTreeNodeView"/> finds it
	/// as a visual ancestor.
	/// </summary>
	public interface ISharpTreeViewItem
	{
		SharpTreeNode Node { get; }
		SharpTreeNodeView NodeView { get; }
		ISharpTreeView ParentTreeView { get; }

		internal SharpTreeViewItemHelper Helper { get; }
	}

	public class SharpTreeViewItem : ListBoxItem, ISharpTreeViewItem
	{
		static SharpTreeViewItem()
		{
			DragDrop.DragEnterEvent.AddClassHandler<SharpTreeViewItem>((x, e) => x.OnDragEnter(e));
			DragDrop.DragOverEvent.AddClassHandler<SharpTreeViewItem>((x, e) => x.OnDragOver(e));
			DragDrop.DropEvent.AddClassHandler<SharpTreeViewItem>((x, e) => x.OnDrop(e));
			DragDrop.DragLeaveEvent.AddClassHandler<SharpTreeViewItem>((x, e) => x.OnDragLeave(e));
		}

		public SharpTreeViewItem()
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
		public SharpTreeView ParentTreeView { get; internal set; }

		ISharpTreeView ISharpTreeViewItem.ParentTreeView => ParentTreeView;

		protected override void OnKeyDown(KeyEventArgs e)
		{
			helper.OnKeyDown(e);
			if (!e.Handled)
				base.OnKeyDown(e);
		}

		protected override AutomationPeer OnCreateAutomationPeer() => new SharpTreeViewItemAutomationPeer(this);

		#region Mouse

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

		#endregion

		#region Drag and Drop

		protected virtual void OnDragEnter(DragEventArgs e)
		{
			ParentTreeView?.HandleDragEnter(this, e);
		}

		protected virtual void OnDragOver(DragEventArgs e)
		{
			ParentTreeView?.HandleDragOver(this, e);
		}

		protected virtual void OnDrop(DragEventArgs e)
		{
			ParentTreeView?.HandleDrop(this, e);
		}

		protected virtual void OnDragLeave(DragEventArgs e)
		{
			ParentTreeView?.HandleDragLeave(this, e);
		}

		#endregion
	}

	/// <summary>
	/// The behaviour that <see cref="SharpTreeViewItem"/> and <see cref="SharpGridViewItem"/> share: the node view, the
	/// editing and page keys, clicks and double clicks, and starting a drag.
	/// </summary>
	internal sealed class SharpTreeViewItemHelper
	{
		static readonly ClickHandler<Tuple<PointerEventArgs, SharpTreeNode>> doubleClickHandler
			= new ClickHandler<Tuple<PointerEventArgs, SharpTreeNode>>();

		readonly ListBoxItem item;
		readonly ISharpTreeViewItem row;

		public SharpTreeViewItemHelper(ListBoxItem item, ISharpTreeViewItem row)
		{
			this.item = item;
			this.row = row;
		}

		SharpTreeNode Node => row.Node;
		ISharpTreeView ParentTreeView => row.ParentTreeView;

		SharpTreeNodeView nodeView;
		public SharpTreeNodeView NodeView
		{
			get { return nodeView; }
			set
			{
				if (nodeView != value)
				{
					nodeView = value;
					nodeView?.UpdateTemplate();
				}
			}
		}

		/// <summary>
		/// Handles the row's keys. The row passes on the keys this leaves unhandled to its base class.
		/// </summary>
		public void OnKeyDown(KeyEventArgs e)
		{
			switch (e.Key) {
				case Key.F2:
					if (Node != null) {
						var selectedItems = ParentTreeView?.Helper.ListBox.SelectedItems;
						if (Node.IsEditable && selectedItems != null && selectedItems.Count == 1 && selectedItems[0] == Node) {
							Node.IsEditing = true;
							e.Handled = true;
						}
					}
					break;
				case Key.Escape:
					if (Node != null) {
						if (Node.IsEditing) {
							Node.IsEditing = false;
							e.Handled = true;
						}
					}
					break;
				case Key.PageUp:
				case Key.PageDown:
					ParentTreeView?.Helper.HandlePageKey(row, e);
					break;
			}
		}

		#region Mouse

		Point startPoint;
		PointerPressedEventArgs dragTrigger;
		bool wasSelected;
		bool wasDoubleClick;

		/// <summary>
		/// Called when the left button is pressed, before the row's base class handles the press
		/// </summary>
		public void OnLeftButtonPressing()
		{
			// A selected row is selected again when the button is released (SharpTreeViewHelper.ShouldTriggerSelection)
			wasSelected = item.IsSelected;
		}

		/// <summary>
		/// Called when the left button is pressed, after the row's base class handled the press
		/// </summary>
		public void OnLeftButtonPressed(PointerPressedEventArgs e)
		{
			if (ParentTreeView != null && ParentTreeView.CanDragAndDrop) {
				startPoint = e.GetPosition(null);
				dragTrigger = e;
				e.Pointer.Capture(item);

				if (e.ClickCount == 2)
					wasDoubleClick = true;
			}

			doubleClickHandler.MouseDown(new Tuple<PointerEventArgs, SharpTreeNode>(e, Node));
		}

		public async Task OnPointerMovedAsync(PointerEventArgs e)
		{
			if (dragTrigger == null || e.Pointer.Captured != item || ParentTreeView == null)
				return;
			var currentPoint = e.GetPosition(null);
			var dragSize = item.GetPlatformSettings()?.GetTapSize(e.Pointer.Type) ?? new Size(4, 4);
			if (Math.Abs(currentPoint.X - startPoint.X) >= dragSize.Width ||
			    Math.Abs(currentPoint.Y - startPoint.Y) >= dragSize.Height) {

				var selection = ParentTreeView.GetTopLevelSelection().ToArray();
				if (Node != null && Node.CanDrag(selection)) {
					var trigger = dragTrigger;
					dragTrigger = null;
					wasSelected = false;
					wasDoubleClick = false;
					e.Pointer.Capture(null);
					await Node.StartDragAsync(trigger, selection);
				}
			}
		}

		private void SingleClickAction(Tuple<PointerEventArgs, SharpTreeNode> context)
		{
			var node = context.Item2;
			if (node == null || ParentTreeView == null)
				return;
			if (!node.IsExpanded && node.SingleClickExpandsChildren)
				if (!node.IsRoot || ParentTreeView.ShowRootExpander)
					node.IsExpanded = !node.IsExpanded;
		}

		private void DoubleClickAction(Tuple<PointerEventArgs, SharpTreeNode> context)
		{
			var e = context.Item1;
			var node = context.Item2;
			if (node != null)
				node.ActivateItem(e);
		}

		/// <summary>
		/// Called when a button is released, after the row's base class handled the release
		/// </summary>
		public void OnPointerReleased(PointerReleasedEventArgs e)
		{
			if (e.InitialPressMouseButton != MouseButton.Left)
				return;

			dragTrigger = null;
			if (Node != null && ParentTreeView != null)
			{
				if (ParentTreeView.CanDragAndDrop)
				{
					if (wasDoubleClick)
					{
						wasDoubleClick = false;
						OnDoubleClick(e);
					}
					else
						SingleClickAction(new Tuple<PointerEventArgs, SharpTreeNode>(e, Node));
				}
				else
					doubleClickHandler.MouseUp(SingleClickAction, DoubleClickAction);
			}

			if (e.Pointer.Captured == item)
				e.Pointer.Capture(null);
			if (wasSelected) {
				wasSelected = false;
				// Make sure the TV doesn't steal focus when double clicking something that will
				// trigger setting focus to eg. the text editor.
				if (!ignoreDeferredSelection)
					ParentTreeView?.Helper.SelectFromDeferredClick(item, e);
			}
			ignoreDeferredSelection = false;
		}

		public void OnPointerCaptureLost()
		{
			dragTrigger = null;
		}

		bool ignoreDeferredSelection = false;
		void OnDoubleClick(RoutedEventArgs e)
		{
			ignoreDeferredSelection = true;
			if (Node == null)
				return;
			Node.ActivateItem(e);
			if (!e.Handled) {
				if (!Node.IsRoot || ParentTreeView.ShowRootExpander) {
					Node.IsExpanded = !Node.IsExpanded;
				}
			}
		}

		#endregion
	}
}
