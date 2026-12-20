using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;

namespace ICSharpCode.TreeView {
	class SharpTreeViewItemAutomationPeer : ListItemAutomationPeer, IExpandCollapseProvider {
		SharpTreeNode node;

		// The owner is a SharpTreeViewItem or a SharpGridViewItem
		internal SharpTreeViewItemAutomationPeer(ListBoxItem owner) : base(owner) {
			owner.PropertyChanged += Owner_PropertyChanged;
			SetNode(((ISharpTreeViewItem)owner).Node);
		}

		ISharpTreeViewItem SharpTreeViewItem => (ISharpTreeViewItem)Owner;

		protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.TreeItem;

		protected override string GetNameCore() {
			var name = AutomationProperties.GetName(Owner);
			if (!string.IsNullOrWhiteSpace(name))
				return name;
			return SharpTreeViewItem.Node?.ToString();
		}

		protected override int GetPositionInSetCore() {
			var node = SharpTreeViewItem.Node;
			if (node?.Parent is null)
				return base.GetPositionInSetCore();
			return node.Parent.Children.IndexOf(node) + 1;
		}

		protected override int GetSizeOfSetCore() {
			var node = SharpTreeViewItem.Node;
			if (node?.Parent is null)
				return base.GetSizeOfSetCore();
			return node.Parent.Children.Count;
		}

		public bool ShowsMenu => false;

		public void Collapse() {
			EnsureEnabled();
			if (SharpTreeViewItem.Node is not SharpTreeNode node || !node.ShowExpander)
				throw new InvalidOperationException();
			node.IsExpanded = false;
		}

		public void Expand() {
			EnsureEnabled();
			if (SharpTreeViewItem.Node is not SharpTreeNode node || !node.ShowExpander)
				throw new InvalidOperationException();
			node.IsExpanded = true;
		}

		public ExpandCollapseState ExpandCollapseState {
			get {
				if (SharpTreeViewItem.Node is not SharpTreeNode node || !node.ShowExpander)
					return ExpandCollapseState.LeafNode;
				return node.IsExpanded ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed;
			}
		}

		void OnPropertyChanged(object sender, PropertyChangedEventArgs e) {
			switch (e.PropertyName) {
			case nameof(SharpTreeNode.IsExpanded):
				if (sender is not SharpTreeNode node || node.Children.Count == 0) return;
				bool newValue = node.IsExpanded;
				bool oldValue = !newValue;
				RaisePropertyChangedEvent(
					ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty,
					oldValue ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed,
					newValue ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed);
				break;
			case nameof(SharpTreeNode.Text):
				RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, null, GetName());
				break;
			}
		}

		void Owner_PropertyChanged(object sender, AvaloniaPropertyChangedEventArgs e) {
			if (e.Property == StyledElement.DataContextProperty)
				SetNode(SharpTreeViewItem.Node);
		}

		void SetNode(SharpTreeNode newNode) {
			if (node == newNode)
				return;
			if (node is not null)
				node.PropertyChanged -= OnPropertyChanged;
			node = newNode;
			if (node is not null)
				node.PropertyChanged += OnPropertyChanged;
			RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, null, GetName());
			RaisePropertyChangedEvent(ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty, null, ExpandCollapseState);
		}
	}
}
