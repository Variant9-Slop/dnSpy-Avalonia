// Copyright (c) AlphaSierraPapa for the SharpDevelop Team (for details please see \doc\copyright.txt)
// This code is distributed under the GNU LGPL (for details please see \doc\license.txt)

using System;
using System.Linq;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace ICSharpCode.TreeView
{
	public class SharpTreeViewItem : ListBoxItem
	{
		static readonly ClickHandler<Tuple<PointerEventArgs, SharpTreeNode>> doubleClickHandler
			= new ClickHandler<Tuple<PointerEventArgs, SharpTreeNode>>();

		static SharpTreeViewItem()
		{
			DragDrop.DragEnterEvent.AddClassHandler<SharpTreeViewItem>((x, e) => x.OnDragEnter(e));
			DragDrop.DragOverEvent.AddClassHandler<SharpTreeViewItem>((x, e) => x.OnDragOver(e));
			DragDrop.DropEvent.AddClassHandler<SharpTreeViewItem>((x, e) => x.OnDrop(e));
			DragDrop.DragLeaveEvent.AddClassHandler<SharpTreeViewItem>((x, e) => x.OnDragLeave(e));
		}

		public SharpTreeNode Node
		{
			get { return DataContext as SharpTreeNode; }
		}

		SharpTreeNodeView nodeView;
		public SharpTreeNodeView NodeView
		{
			get { return nodeView; }
			internal set
			{
				if (nodeView != value)
				{
					nodeView = value;
					nodeView?.UpdateTemplate();
				}
			}
		}
		public SharpTreeView ParentTreeView { get; internal set; }

		protected override void OnKeyDown(KeyEventArgs e)
		{
			switch (e.Key) {
				case Key.F2:
					if (Node != null) {
						if (Node.IsEditable && ParentTreeView != null && ParentTreeView.SelectedItems.Count == 1 && ParentTreeView.SelectedItems[0] == Node) {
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
					ParentTreeView?.HandlePageKey(this, e);
					break;
			}
			if (!e.Handled)
				base.OnKeyDown(e);
		}

		protected override AutomationPeer OnCreateAutomationPeer() => new SharpTreeViewItemAutomationPeer(this);

		#region Mouse

		Point startPoint;
		PointerPressedEventArgs dragTrigger;
		bool wasSelected;
		bool wasDoubleClick;

		protected override void OnPointerPressed(PointerPressedEventArgs e)
		{
			if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) {
				base.OnPointerPressed(e);
				return;
			}

			// A selected row is selected again when the button is released (SharpTreeView.ShouldTriggerSelection)
			wasSelected = IsSelected;
			base.OnPointerPressed(e);

			if (ParentTreeView != null && ParentTreeView.CanDragAndDrop) {
				startPoint = e.GetPosition(null);
				dragTrigger = e;
				e.Pointer.Capture(this);

				if (e.ClickCount == 2)
					wasDoubleClick = true;
			}

			doubleClickHandler.MouseDown(new Tuple<PointerEventArgs, SharpTreeNode>(e, Node));
		}

		protected override async void OnPointerMoved(PointerEventArgs e)
		{
			base.OnPointerMoved(e);
			if (dragTrigger == null || e.Pointer.Captured != this || ParentTreeView == null)
				return;
			var currentPoint = e.GetPosition(null);
			var dragSize = this.GetPlatformSettings()?.GetTapSize(e.Pointer.Type) ?? new Size(4, 4);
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

		protected override void OnPointerReleased(PointerReleasedEventArgs e)
		{
			base.OnPointerReleased(e);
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

			if (e.Pointer.Captured == this)
				e.Pointer.Capture(null);
			if (wasSelected) {
				wasSelected = false;
				// Make sure the TV doesn't steal focus when double clicking something that will
				// trigger setting focus to eg. the text editor.
				if (!ignoreDeferredSelection)
					ParentTreeView?.SelectFromDeferredClick(this, e);
			}
			ignoreDeferredSelection = false;
		}

		protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
		{
			base.OnPointerCaptureLost(e);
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
}
