using Avalonia.Automation.Peers;

namespace ICSharpCode.TreeView {
	class SharpTreeViewAutomationPeer : ListBoxAutomationPeer {
		internal SharpTreeViewAutomationPeer(SharpTreeView owner) : base(owner) { }

		protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Tree;
	}
}
