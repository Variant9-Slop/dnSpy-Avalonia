// Copyright (c) AlphaSierraPapa for the SharpDevelop Team (for details please see \doc\copyright.txt)
// This code is distributed under the GNU LGPL (for details please see \doc\license.txt)

using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace ICSharpCode.TreeView
{
	/// <summary>
	/// Shows a node's row: indent, expander, check box, icon and text. Its data context is the
	/// <see cref="SharpTreeNode"/>, which it inherits from its row (<see cref="ISharpTreeViewItem"/>).
	/// </summary>
	public class SharpTreeNodeView : TemplatedControl
	{
		static SharpTreeNodeView()
		{
			FocusableProperty.OverrideDefaultValue<SharpTreeNodeView>(false);
		}

		public static readonly StyledProperty<IBrush> TextBackgroundProperty =
			AvaloniaProperty.Register<SharpTreeNodeView, IBrush>(nameof(TextBackground));

		public IBrush TextBackground
		{
			get { return GetValue(TextBackgroundProperty); }
			set { SetValue(TextBackgroundProperty, value); }
		}

		public SharpTreeNode Node
		{
			get { return DataContext as SharpTreeNode; }
		}

		public ISharpTreeViewItem ParentItem { get; private set; }

		public static readonly StyledProperty<Control> CellEditorProperty =
			AvaloniaProperty.Register<SharpTreeNodeView, Control>(nameof(CellEditor));

		public Control CellEditor {
			get { return GetValue(CellEditorProperty); }
			set { SetValue(CellEditorProperty, value); }
		}

		public ISharpTreeView ParentTreeView
		{
			get { return ParentItem?.ParentTreeView; }
		}

		internal LinesRenderer LinesRenderer { get; private set; }

		Control spacer;
		Control expander;
		Decorator textEditorContainer;

		protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
		{
			base.OnApplyTemplate(e);
			LinesRenderer = e.NameScope.Find<LinesRenderer>("linesRenderer");
			spacer = e.NameScope.Find<Control>("spacer");
			expander = e.NameScope.Find<Control>("expander");
			textEditorContainer = e.NameScope.Find<Decorator>("textEditorContainer");
			UpdateTemplate();
			OnIsEditingChanged();
		}

		protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
		{
			base.OnAttachedToVisualTree(e);
			ParentItem = this.FindAncestorOfType<ISharpTreeViewItem>();
			if (ParentItem != null)
				ParentItem.Helper.NodeView = this;
		}

		SharpTreeNode subscribedNode;

		protected override void OnDataContextChanged(EventArgs e)
		{
			base.OnDataContextChanged(e);
			var node = Node;
			if (subscribedNode != node) {
				if (subscribedNode != null)
					subscribedNode.PropertyChanged -= Node_PropertyChanged;
				subscribedNode = node;
				if (node != null)
					node.PropertyChanged += Node_PropertyChanged;
				UpdateTemplate();
				OnIsEditingChanged();
			}
		}

		protected virtual void Node_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			var node = (SharpTreeNode)sender;
			if (e.PropertyName == "IsEditing") {
				OnIsEditingChanged();
			} else if (e.PropertyName == "IsLast") {
				var treeView = ParentTreeView;
				if (treeView != null && treeView.ShowLines && Node != null) {
					foreach (var child in Node.VisibleDescendantsAndSelf()) {
						var container = treeView.Helper.ListBox.ContainerFromItem(child) as ISharpTreeViewItem;
						if (container != null && container.NodeView != null && container.NodeView.LinesRenderer != null) {
							container.NodeView.LinesRenderer.InvalidateVisual();
						}
					}
				}
			} else if (e.PropertyName == "IsExpanded") {
				if (node.IsExpanded)
					ParentTreeView?.Helper.HandleExpanding(node);
			}
		}

		void OnIsEditingChanged()
		{
			if (textEditorContainer == null)
				return;

			if (Node != null && Node.IsEditing) {
				if (CellEditor == null)
					textEditorContainer.Child = new EditTextBox() { Item = ParentItem };
				else
					textEditorContainer.Child = CellEditor;
			}
			else {
				textEditorContainer.Child = null;
			}
		}

		protected internal virtual void UpdateTemplate()
		{
			if (spacer == null || Node == null || ParentTreeView == null)
				return;

			spacer.Width = CalculateIndent(Node);

			if (expander != null) {
				if (ParentTreeView.Root == Node && !ParentTreeView.ShowRootExpander) {
					expander.IsVisible = false;
				}
				else {
					expander.ClearValue(IsVisibleProperty);
				}
			}
		}

		protected internal double CalculateIndent(SharpTreeNode node)
		{
			var result = 19 * node.Level;
			if (ParentTreeView.ShowRoot) {
				if (!ParentTreeView.ShowRootExpander) {
					if (ParentTreeView.Root != node) {
						result -= 15;
					}
				}
			}
			else {
				result -= 19;
			}
			if (result < 0) {
				// BUG: Node is sometimes an already deleted node so result will be set to 0 above
				//		and will eventually get a negative value.
				result = 0;
			}
			return result;
		}
	}
}
