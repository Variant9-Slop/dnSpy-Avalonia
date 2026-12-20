// Copyright (c) AlphaSierraPapa for the SharpDevelop Team (for details please see \doc\copyright.txt)
// This code is distributed under the GNU LGPL (for details please see \doc\license.txt)

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Selection;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace ICSharpCode.TreeView
{
	/// <summary>
	/// A control that shows the nodes of a <see cref="SharpTreeNode"/> tree as rows: <see cref="SharpTreeView"/>, or
	/// <see cref="SharpGridView"/>, which shows them in columns.
	/// </summary>
	public interface ISharpTreeView
	{
		SharpTreeNode Root { get; set; }
		bool ShowRoot { get; set; }
		bool ShowRootExpander { get; }
		bool ShowLines { get; set; }
		bool CanDragAndDrop { get; set; }
		bool IsTextSearchCaseSensitive { get; }
		void FocusNode(SharpTreeNode node);
		void ScrollIntoView(SharpTreeNode node);
		IEnumerable<SharpTreeNode> GetTopLevelSelection();

		internal SharpTreeViewHelper Helper { get; }
		internal void UpdateSelection(int index, bool select, bool rangeModifier, bool toggleModifier);
	}

	public class SharpTreeView : ListBox, ISharpTreeView
	{
		static SharpTreeView()
		{
			// Focusable, so the tree takes focus when it has no selected row
			FocusableProperty.OverrideDefaultValue<SharpTreeView>(true);
			SelectionModeProperty.OverrideDefaultValue<SharpTreeView>(SelectionMode.Multiple);
			IsTextSearchEnabledProperty.OverrideDefaultValue<SharpTreeView>(true);
			// The view stays where it is when rows are inserted or removed above the selection
			AutoScrollToSelectedItemProperty.OverrideDefaultValue<SharpTreeView>(false);

			SelectionChangedEvent.AddClassHandler<SharpTreeView>((x, e) => x.OnSelectionChanged(e));
			DragDrop.DragEnterEvent.AddClassHandler<SharpTreeView>((x, e) => x.OnDragEnter(e));
			DragDrop.DragOverEvent.AddClassHandler<SharpTreeView>((x, e) => x.OnDragOver(e));
			DragDrop.DropEvent.AddClassHandler<SharpTreeView>((x, e) => x.OnDrop(e));
		}

		public SharpTreeView()
		{
			helper = new SharpTreeViewHelper(this, this);
			GetPreviewInsideTextBackground = () => FindBrush(PreviewInsideTextBackgroundKey);
			GetPreviewInsideForeground = () => FindBrush(PreviewInsideForegroundKey);
		}

		public static readonly StyledProperty<bool> CanDragAndDropProperty =
			AvaloniaProperty.Register<SharpTreeView, bool>(nameof(CanDragAndDrop), true);

		public bool CanDragAndDrop {
			get { return GetValue(CanDragAndDropProperty); }
			set { SetValue(CanDragAndDropProperty, value); }
		}

		public static readonly StyledProperty<SharpTreeNode> RootProperty =
			AvaloniaProperty.Register<SharpTreeView, SharpTreeNode>(nameof(Root));

		public SharpTreeNode Root
		{
			get { return GetValue(RootProperty); }
			set { SetValue(RootProperty, value); }
		}

		public static readonly StyledProperty<bool> ShowRootProperty =
			AvaloniaProperty.Register<SharpTreeView, bool>(nameof(ShowRoot), true);

		public bool ShowRoot
		{
			get { return GetValue(ShowRootProperty); }
			set { SetValue(ShowRootProperty, value); }
		}

		public static readonly StyledProperty<bool> ShowRootExpanderProperty =
			AvaloniaProperty.Register<SharpTreeView, bool>(nameof(ShowRootExpander), false);

		public bool ShowRootExpander
		{
			get { return GetValue(ShowRootExpanderProperty); }
			set { SetValue(ShowRootExpanderProperty, value); }
		}

		public static readonly StyledProperty<bool> AllowDropOrderProperty =
			AvaloniaProperty.Register<SharpTreeView, bool>(nameof(AllowDropOrder));

		public bool AllowDropOrder
		{
			get { return GetValue(AllowDropOrderProperty); }
			set { SetValue(AllowDropOrderProperty, value); }
		}

		public static readonly StyledProperty<bool> ShowLinesProperty =
			AvaloniaProperty.Register<SharpTreeView, bool>(nameof(ShowLines), true);

		public bool ShowLines
		{
			get { return GetValue(ShowLinesProperty); }
			set { SetValue(ShowLinesProperty, value); }
		}

		public static readonly StyledProperty<bool> IsTextSearchCaseSensitiveProperty =
			AvaloniaProperty.Register<SharpTreeView, bool>(nameof(IsTextSearchCaseSensitive));

		/// <summary>
		/// Gets or sets whether type-ahead search compares case.
		/// </summary>
		public bool IsTextSearchCaseSensitive
		{
			get { return GetValue(IsTextSearchCaseSensitiveProperty); }
			set { SetValue(IsTextSearchCaseSensitiveProperty, value); }
		}

		public static bool GetShowAlternation(AvaloniaObject obj)
		{
			return obj.GetValue(ShowAlternationProperty);
		}

		public static void SetShowAlternation(AvaloniaObject obj, bool value)
		{
			obj.SetValue(ShowAlternationProperty, value);
		}

		public static readonly AttachedProperty<bool> ShowAlternationProperty =
			AvaloniaProperty.RegisterAttached<SharpTreeView, Control, bool>("ShowAlternation", false, inherits: true);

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
			return new SharpTreeViewItem();
		}

		protected override bool NeedsContainerOverride(object item, int index, out object recycleKey)
		{
			return NeedsContainer<SharpTreeViewItem>(item, out recycleKey);
		}

		protected override void PrepareContainerForItemOverride(Control container, object item, int index)
		{
			base.PrepareContainerForItemOverride(container, item, index);
			var item2 = (SharpTreeViewItem)container;
			item2.ParentTreeView = this;
			// Make sure that the line renderer takes into account the new bound data
			item2.NodeView?.LinesRenderer?.InvalidateVisual();
		}

		protected override void ClearContainerForItemOverride(Control container)
		{
			var item2 = container as SharpTreeViewItem;
			// Null, not cleared: a cleared container would inherit the tree's data context, which its node view's
			// bindings (typed to a node) can't use
			if (item2 != null)
				item2.DataContext = null;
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

		ScrollViewer ScrollViewer => Scroll as ScrollViewer;

		/// <summary>
		/// Scrolls the specified node in view and sets keyboard focus on it.
		/// </summary>
		public void FocusNode(SharpTreeNode node) => helper.FocusNode(node);

		public void ScrollIntoView(SharpTreeNode node) => helper.ScrollIntoView(node);

		protected override AutomationPeer OnCreateAutomationPeer() => new SharpTreeViewAutomationPeer(this);

		#region Track selection

		protected virtual void OnSelectionChanged(SelectionChangedEventArgs e) => helper.OnSelectionChanged(e);

		#endregion

		#region Drag and Drop
		protected virtual void OnDragEnter(DragEventArgs e)
		{
			OnDragOver(e);
		}

		protected virtual void OnDragOver(DragEventArgs e)
		{
			e.DragEffects = DragDropEffects.None;

			if (Root != null && !ShowRoot) {
				e.Handled = true;
				Root.CanDrop(e, Root.Children.Count);
			}
		}

		protected virtual void OnDrop(DragEventArgs e)
		{
			e.DragEffects = DragDropEffects.None;

			if (Root != null && !ShowRoot) {
				e.Handled = true;
				Root.InternalDrop(e, Root.Children.Count);
			}
		}

		internal void HandleDragEnter(SharpTreeViewItem item, DragEventArgs e)
		{
			HandleDragOver(item, e);
		}

		internal void HandleDragOver(SharpTreeViewItem item, DragEventArgs e)
		{
			HidePreview();

			var target = GetDropTarget(item, e);
			if (target != null) {
				e.Handled = true;
				ShowPreview(target.Item, target.Place);
			}

			var sv = ScrollViewer;
			if (sv == null || item.NodeView == null)
				return;
			double tolerance = item.NodeView.Bounds.Height / 2;
			double verticalPos = e.GetPosition(this).Y;

			// take the difference between tolerance and position to scroll more rapidly as tolerance gap closes
			if (verticalPos < tolerance) {
				sv.Offset = sv.Offset.WithY(Math.Max(0, sv.Offset.Y - (tolerance - verticalPos)));
			}
			else if (verticalPos > Bounds.Height - tolerance) {
				sv.Offset = sv.Offset.WithY(sv.Offset.Y + (verticalPos - Bounds.Height + tolerance));
			}
		}

		internal void HandleDrop(SharpTreeViewItem item, DragEventArgs e)
		{
			try {
				HidePreview();

				var target = GetDropTarget(item, e);
				if (target != null) {
					e.Handled = true;
					target.Node.InternalDrop(e, target.Index);
				}
			} catch (Exception ex) {
				Debug.WriteLine(ex.ToString());
				throw;
			}
		}

		internal void HandleDragLeave(SharpTreeViewItem item, DragEventArgs e)
		{
			HidePreview();
			e.Handled = true;
		}

		class DropTarget
		{
			public SharpTreeViewItem Item;
			public DropPlace Place;
			public double Y;
			public SharpTreeNode Node;
			public int Index;
		}

		DropTarget GetDropTarget(SharpTreeViewItem item, DragEventArgs e)
		{
			var dropTargets = BuildDropTargets(item, e);
			var y = e.GetPosition(item).Y;
			foreach (var target in dropTargets) {
				if (target.Y >= y) {
					return target;
				}
			}
			return null;
		}

		List<DropTarget> BuildDropTargets(SharpTreeViewItem item, DragEventArgs e)
		{
			var result = new List<DropTarget>();
			var node = item.Node;

			if (AllowDropOrder) {
				TryAddDropTarget(result, item, DropPlace.Before, e);
			}

			TryAddDropTarget(result, item, DropPlace.Inside, e);

			if (AllowDropOrder) {
				if (node != null && node.IsExpanded && node.Children.Count > 0) {
					var firstChildIndex = helper.Flattener?.IndexOf(node.Children[0]) ?? -1;
					var firstChildItem = firstChildIndex < 0 ? null : ContainerFromIndex(firstChildIndex) as SharpTreeViewItem;
					if (firstChildItem != null)
						TryAddDropTarget(result, firstChildItem, DropPlace.Before, e);
				}
				else {
					TryAddDropTarget(result, item, DropPlace.After, e);
				}
			}

			var h = item.Bounds.Height;
			var y1 = 0.2 * h;
			var y2 = h / 2;
			var y3 = h - y1;

			if (result.Count == 2) {
				if (result[0].Place == DropPlace.Inside &&
				    result[1].Place != DropPlace.Inside) {
					result[0].Y = y3;
				}
				else if (result[0].Place != DropPlace.Inside &&
				         result[1].Place == DropPlace.Inside) {
					result[0].Y = y1;
				}
				else {
					result[0].Y = y2;
				}
			}
			else if (result.Count == 3) {
				result[0].Y = y1;
				result[1].Y = y3;
			}
			if (result.Count > 0) {
				result[result.Count - 1].Y = h;
			}
			return result;
		}

		void TryAddDropTarget(List<DropTarget> targets, SharpTreeViewItem item, DropPlace place, DragEventArgs e)
		{
			SharpTreeNode node;
			int index;

			GetNodeAndIndex(item, place, out node, out index);

			if (node != null) {
				e.DragEffects = DragDropEffects.None;
				if (node.CanDrop(e, index)) {
					DropTarget target = new DropTarget() {
						Item = item,
						Place = place,
						Node = node,
						Index = index
					};
					targets.Add(target);
				}
			}
		}

		void GetNodeAndIndex(SharpTreeViewItem item, DropPlace place, out SharpTreeNode node, out int index)
		{
			node = null;
			index = 0;

			if (item.Node == null) {
			}
			else if (place == DropPlace.Inside) {
				node = item.Node;
				index = node.Children.Count;
			}
			else if (place == DropPlace.Before) {
				if (item.Node.Parent != null) {
					node = item.Node.Parent;
					index = node.Children.IndexOf(item.Node);
				}
			}
			else {
				if (item.Node.Parent != null) {
					node = item.Node.Parent;
					index = node.Children.IndexOf(item.Node) + 1;
				}
			}
		}

		SharpTreeNodeView previewNodeView;
		InsertMarker insertMarker;
		GeneralAdorner insertMarkerAdorner;
		DropPlace previewPlace;

		enum DropPlace
		{
			Before, Inside, After
		}

		/// <summary>
		/// Resource key of the text background of a node that the dragged nodes would be dropped into.
		/// </summary>
		public const string PreviewInsideTextBackgroundKey = "SharpTreeViewHighlightBrush";

		/// <summary>
		/// Resource key of the text foreground of a node that the dragged nodes would be dropped into.
		/// </summary>
		public const string PreviewInsideForegroundKey = "SharpTreeViewHighlightTextBrush";

		public Func<IBrush> GetPreviewInsideTextBackground;
		public Func<IBrush> GetPreviewInsideForeground;

		IBrush FindBrush(string key) => this.TryFindResource(key, ActualThemeVariant, out var value) ? value as IBrush : null;

		void ShowPreview(SharpTreeViewItem item, DropPlace place)
		{
			previewNodeView = item.NodeView;
			previewPlace = place;
			if (previewNodeView == null)
				return;

			if (place == DropPlace.Inside) {
				previewNodeView.TextBackground = GetPreviewInsideTextBackground();
				previewNodeView.Foreground = GetPreviewInsideForeground();
			}
			else {
				if (insertMarker == null) {
					var adornerLayer = AdornerLayer.GetAdornerLayer(this);
					if (adornerLayer == null)
						return;
					insertMarker = new InsertMarker();
					insertMarkerAdorner = new GeneralAdorner(this) { Child = insertMarker };
					adornerLayer.Children.Add(insertMarkerAdorner);
				}

				insertMarker.IsVisible = true;

				var p1 = previewNodeView.TranslatePoint(new Point(), this) ?? new Point();
				var p = new Point(p1.X + previewNodeView.CalculateIndent(item.Node) + 4.5, p1.Y - 3);

				if (place == DropPlace.After) {
					p = p.WithY(p.Y + previewNodeView.Bounds.Height);
				}

				insertMarker.Margin = new Thickness(p.X, p.Y, 0, 0);

				SharpTreeNodeView secondNodeView = null;
				var index = helper.Flattener.IndexOf(item.Node);

				if (place == DropPlace.Before) {
					if (index > 0) {
						secondNodeView = (ContainerFromIndex(index - 1) as SharpTreeViewItem)?.NodeView;
					}
				}
				else if (index + 1 < helper.Flattener.Count) {
					secondNodeView = (ContainerFromIndex(index + 1) as SharpTreeViewItem)?.NodeView;
				}

				var w = p1.X + previewNodeView.Bounds.Width - p.X;

				if (secondNodeView != null) {
					var p2 = secondNodeView.TranslatePoint(new Point(), this) ?? new Point();
					w = Math.Max(w, p2.X + secondNodeView.Bounds.Width - p.X);
				}

				insertMarker.Width = w + 10;
			}
		}

		void HidePreview()
		{
			if (previewNodeView != null) {
				previewNodeView.ClearValue(SharpTreeNodeView.TextBackgroundProperty);
				previewNodeView.ClearValue(SharpTreeNodeView.ForegroundProperty);
				if (insertMarker != null) {
					insertMarker.IsVisible = false;
				}
				previewNodeView = null;
			}
		}

		protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
		{
			base.OnDetachedFromVisualTree(e);
			if (insertMarkerAdorner != null) {
				(insertMarkerAdorner.Parent as AdornerLayer)?.Children.Remove(insertMarkerAdorner);
				insertMarkerAdorner = null;
				insertMarker = null;
			}
		}
		#endregion

		/// <summary>
		/// Gets the selected items which do not have any of their ancestors selected.
		/// </summary>
		public IEnumerable<SharpTreeNode> GetTopLevelSelection() => helper.GetTopLevelSelection();

		public void SetSelectedNodes(IEnumerable<SharpTreeNode> nodes) => helper.SetSelectedNodes(nodes);
	}

	/// <summary>
	/// The behaviour that <see cref="SharpTreeView"/> and <see cref="SharpGridView"/> share: showing the tree's visible
	/// nodes as rows, keeping the selection when nodes are hidden, the keyboard, deferred selection on click, and
	/// type-ahead search.
	/// </summary>
	internal sealed class SharpTreeViewHelper
	{
		readonly ListBox listBox;
		readonly ISharpTreeView tree;

		public SharpTreeViewHelper(ListBox listBox, ISharpTreeView tree)
		{
			this.listBox = listBox;
			this.tree = tree;
		}

		public ListBox ListBox => listBox;

		TreeFlattener flattener;
		bool updatesLocked;

		public TreeFlattener Flattener => flattener;

		public IDisposable LockUpdates() => new UpdateLock(this);

		class UpdateLock : IDisposable
		{
			SharpTreeViewHelper instance;

			public UpdateLock(SharpTreeViewHelper instance)
			{
				this.instance = instance;
				this.instance.updatesLocked = true;
			}

			public void Dispose() => instance.updatesLocked = false;
		}

		public void Reload()
		{
			if (flattener != null) {
				flattener.Stop();
				flattener.CollectionChanged -= flattener_CollectionChanging;
				flattener.CollectionChanged -= flattener_CollectionChanged;
			}
			var root = tree.Root;
			if (root != null) {
				if (!(tree.ShowRoot && tree.ShowRootExpander)) {
					root.IsExpanded = true;
				}
				flattener = new TreeFlattener(root, tree.ShowRoot);
				// The first handler sees the selection before the list processes the change, the second one after.
				flattener.CollectionChanged += flattener_CollectionChanging;
				listBox.ItemsSource = flattener;
				flattener.CollectionChanged += flattener_CollectionChanged;
			}
		}

		bool hiddenNodesWereSelected;
		bool hadKeyboardFocusWithin;

		void flattener_CollectionChanging(object sender, NotifyCollectionChangedEventArgs e)
		{
			hiddenNodesWereSelected = false;
			if (e.Action == NotifyCollectionChangedAction.Remove && listBox.ItemCount > 0) {
				foreach (SharpTreeNode node in e.OldItems) {
					if (node.IsSelected) {
						hiddenNodesWereSelected = true;
						break;
					}
				}
				hadKeyboardFocusWithin = listBox.IsKeyboardFocusWithin;
			}
		}

		void flattener_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			// Hidden nodes have left the selection; if none remain selected, select the node above them
			if (hiddenNodesWereSelected) {
				hiddenNodesWereSelected = false;
				if (!updatesLocked)
					UpdateFocusedNode(Math.Max(0, e.OldStartingIndex - 1), hadKeyboardFocusWithin);
			}
		}

		void UpdateFocusedNode(int topSelectedIndex, bool focus)
		{
			if (updatesLocked) return;
			if (listBox.SelectedItem == null && topSelectedIndex < listBox.ItemCount) {
				listBox.SelectedIndex = topSelectedIndex;
				if (listBox.SelectedItem != null && focus)
					FocusNode((SharpTreeNode)listBox.SelectedItem);
			}
		}

		bool doNotScrollOnExpanding;

		/// <summary>
		/// Handles the node expanding event in the tree view.
		/// This method gets called only if the node is in the visible region (a SharpTreeNodeView exists).
		/// </summary>
		public void HandleExpanding(SharpTreeNode node)
		{
			if (doNotScrollOnExpanding)
				return;
			SharpTreeNode lastVisibleChild = node;
			while (true) {
				SharpTreeNode tmp = lastVisibleChild.Children.LastOrDefault(c => c.IsVisible);
				if (tmp != null) {
					lastVisibleChild = tmp;
				} else {
					break;
				}
			}
			if (lastVisibleChild != node) {
				Debug.Assert(flattener != null);
				if (flattener == null)
					return;
				// The children are laid out by the time the Loaded priority runs, so the number of
				// rows that fit on a page is known.
				Dispatcher.UIThread.Post(() => {
					if (flattener == null)
						return;
					var itemsPerPage = GetFullyVisibleRange(out _, out _);
					int nodeIndex = flattener.IndexOf(node);
					int lastVisibleChildIndex = flattener.IndexOf(lastVisibleChild);
					if (itemsPerPage > 0 && nodeIndex >= 0 && lastVisibleChildIndex >= 0) {
						int lastIndex = Math.Min(lastVisibleChildIndex, nodeIndex + itemsPerPage - 1);
						listBox.ScrollIntoView(lastIndex);
						listBox.ScrollIntoView(nodeIndex);
					}
				}, DispatcherPriority.Loaded);
			}
		}

		ScrollViewer ScrollViewer => listBox.Scroll as ScrollViewer;

		/// <summary>
		/// Gets the number of rows that are completely inside the viewport and the indexes of the first and last one.
		/// </summary>
		int GetFullyVisibleRange(out int first, out int last)
		{
			first = -1;
			last = -1;
			var sv = ScrollViewer;
			if (sv == null)
				return 0;
			double viewportHeight = sv.Viewport.Height;
			// The rows are measured from the top of the viewport, the scroll viewer's content presenter (a SharpGridView's
			// column headers are above it)
			Visual viewport = sv.Presenter ?? (Visual)sv;
			foreach (var container in listBox.GetRealizedContainers()) {
				if (!container.IsVisible)
					continue;
				int index = listBox.IndexFromContainer(container);
				if (index < 0)
					continue;
				var pos = container.TranslatePoint(new Point(), viewport);
				if (pos == null)
					continue;
				double top = pos.Value.Y;
				double bottom = top + container.Bounds.Height;
				const double epsilon = 0.5;
				if (top >= -epsilon && bottom <= viewportHeight + epsilon) {
					if (first < 0 || index < first)
						first = index;
					if (index > last)
						last = index;
				}
			}
			return first < 0 ? 0 : last - first + 1;
		}

		/// <summary>
		/// Handles the tree's keys. The control passes on the keys this leaves unhandled to its base class.
		/// </summary>
		public void OnKeyDown(KeyEventArgs e)
		{
			ISharpTreeViewItem container = e.Source as ISharpTreeViewItem;
			if (container != null && container.Node != null) switch (e.Key) {
				case Key.Left:
					if (IsOwnContainer(container)) {
						if (container.Node.IsExpanded) {
							container.Node.IsExpanded = false;
						} else if (container.Node.Parent != null) {
							NavigateTo(flattener?.IndexOf(container.Node.Parent) ?? -1, e.KeyModifiers);
						}
						e.Handled = true;
					}
					break;
				case Key.Right:
					if (IsOwnContainer(container)) {
						if (!container.Node.IsExpanded && container.Node.ShowExpander) {
							container.Node.IsExpanded = true;
						} else if (container.Node.Children.Count > 0) {
							// jump to first child:
							int index = listBox.IndexFromContainer((Control)container);
							if (index >= 0)
								NavigateTo(index + 1, e.KeyModifiers);
						}
						e.Handled = true;
					}
					break;
				case Key.Enter:
					if (e.KeyModifiers == KeyModifiers.None && listBox.SelectedItems.Count == 1 && listBox.SelectedItem == container.Node) {
						e.Handled = true;
						container.Node.ActivateItem(e);
					}
					break;
				case Key.Space:
					if (e.KeyModifiers == KeyModifiers.None && listBox.SelectedItems.Count == 1 && listBox.SelectedItem == container.Node) {
						if (container.Node.IsCheckable) {
							if (container.Node.IsChecked == null) // If partially selected, we want to select everything
								container.Node.IsChecked = true;
							else
								container.Node.IsChecked = !container.Node.IsChecked;
						} else {
							container.Node.ActivateItem(e);
						}
						// The space key selects the (already selected) item if the node doesn't use it
						e.Handled = true;
					}
					break;
				case Key.Add:
					if (IsOwnContainer(container)) {
						container.Node.IsExpanded = true;
						e.Handled = true;
					}
					break;
				case Key.Subtract:
					if (IsOwnContainer(container)) {
						container.Node.IsExpanded = false;
						e.Handled = true;
					}
					break;
				case Key.Multiply:
					if (IsOwnContainer(container)) {
						container.Node.IsExpanded = true;
						ExpandRecursively(container.Node);
						e.Handled = true;
					}
					break;
				case Key.Back:
					if (listBox.IsTextSearchEnabled) {
						var instance = SharpTreeViewTextSearch.GetInstance(listBox, tree);
						if (instance != null) {
							instance.RevertLastCharacter();
							e.Handled = true;
						}
					}
					break;
			}
			if (!e.Handled)
				HandlePageKey(container, e);
		}

		bool IsOwnContainer(ISharpTreeViewItem container) => ItemsControl.ItemsControlFromItemContainer((Control)container) == listBox;

		/// <summary>
		/// Moves keyboard focus to the row at <paramref name="index"/> and updates the selection the way
		/// keyboard navigation does: Shift extends it from the anchor, Ctrl+Shift adds that range, Ctrl leaves
		/// it unchanged.
		/// </summary>
		void NavigateTo(int index, KeyModifiers modifiers)
		{
			if (index < 0 || index >= listBox.ItemCount)
				return;
			bool shift = (modifiers & KeyModifiers.Shift) != 0;
			bool ctrl = (modifiers & KeyModifiers.Control) != 0;
			if (!ctrl || shift) {
				bool multi = listBox.SelectionMode.HasFlag(SelectionMode.Multiple);
				// Ctrl+Shift adds the range to the selection
				tree.UpdateSelection(index, true, rangeModifier: shift && multi, toggleModifier: ctrl && shift);
			}
			listBox.ScrollIntoView(index);
			listBox.ContainerFromIndex(index)?.Focus(NavigationMethod.Directional, modifiers);
		}

		/// <summary>
		/// Handles PageUp and PageDown. Rows call it before the key reaches the scroll viewer, which would
		/// only scroll.
		/// </summary>
		public void HandlePageKey(ISharpTreeViewItem container, KeyEventArgs e)
		{
			if (e.Key == Key.PageUp || e.Key == Key.PageDown) {
				if (NavigateByPage(container, e.Key == Key.PageDown, e.KeyModifiers))
					e.Handled = true;
			}
		}

		/// <summary>
		/// PageDown moves to the last row that is completely visible; on that row, it scrolls a page down
		/// and moves to the new last row. PageUp does the same upwards.
		/// </summary>
		bool NavigateByPage(ISharpTreeViewItem container, bool down, KeyModifiers modifiers)
		{
			if (listBox.ItemCount == 0)
				return false;
			int current = container != null && IsOwnContainer(container) ? listBox.IndexFromContainer((Control)container) : -1;
			if (current >= 0)
				listBox.ScrollIntoView(current);
			int pageSize = GetFullyVisibleRange(out int first, out int last);
			if (pageSize == 0)
				return false;
			int target;
			if (current < 0)
				target = down ? last : first;
			else if (down)
				target = current == last ? Math.Min(listBox.ItemCount - 1, current + pageSize) : last;
			else
				target = current == first ? Math.Max(0, current - pageSize) : first;
			NavigateTo(target, modifiers);
			return true;
		}

		/// <summary>
		/// Returns false for the keys the tree handles itself; otherwise the base class decides.
		/// </summary>
		public bool ShouldTriggerSelection(Visual selectable, KeyEventArgs eventArgs)
		{
			// Enter is left to ActivateItem() and the application's key handlers.
			if (eventArgs.Key == Key.Enter)
				return false;
			if (eventArgs.Key == Key.Space) {
				// Alt+Space is the window's system menu
				if ((eventArgs.KeyModifiers & (KeyModifiers.Alt | KeyModifiers.Control)) == KeyModifiers.Alt)
					return false;
				// Space on the only selected node is handled by OnKeyDown()
				if (eventArgs.KeyModifiers == KeyModifiers.None && selectable is ISharpTreeViewItem item &&
				    listBox.SelectedItems.Count == 1 && listBox.SelectedItem == item.Node && item.Node != null)
					return false;
			}
			return true;
		}

		/// <summary>
		/// Returns false for clicks the tree handles itself; otherwise the base class decides.
		/// </summary>
		public bool ShouldTriggerSelection(Visual selectable, PointerEventArgs eventArgs)
		{
			// A left click on a selected row selects when the button is released, so that a multiple
			// selection can be dragged (SharpTreeViewItemHelper.OnPointerReleased).
			if (selectable is ISharpTreeViewItem and ListBoxItem { IsSelected: true } &&
			    eventArgs.Pointer.Type == PointerType.Mouse &&
			    eventArgs.Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonPressed)
				return false;
			return true;
		}

		/// <summary>
		/// Selects a row clicked with the left button after the button was released.
		/// </summary>
		public void SelectFromDeferredClick(ListBoxItem item, PointerReleasedEventArgs e)
		{
			int index = listBox.IndexFromContainer(item);
			if (index < 0)
				return;
			if (!new Rect(item.Bounds.Size).Contains(e.GetPosition(item)))
				return;
			item.Focus(NavigationMethod.Pointer, e.KeyModifiers);
			tree.UpdateSelection(index, true,
				ItemSelectionEventTriggers.HasRangeSelectionModifier(item, e),
				ItemSelectionEventTriggers.HasToggleSelectionModifier(item, e));
		}

		public void OnTextInput(TextInputEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.Text) && listBox.IsTextSearchEnabled && (e.Source == listBox || ItemsControl.ItemsControlFromItemContainer(e.Source as Control) == listBox)) {
				var instance = SharpTreeViewTextSearch.GetInstance(listBox, tree);
				if (instance != null) {
					instance.Search(e.Text);
					e.Handled = true;
				}
			}
		}

		void ExpandRecursively(SharpTreeNode node)
		{
			if (node.CanExpandRecursively) {
				node.IsExpanded = true;
				foreach (SharpTreeNode child in node.Children) {
					ExpandRecursively(child);
				}
			}
		}

		public void FocusNode(SharpTreeNode node)
		{
			if (node == null)
				throw new ArgumentNullException("node");
			ScrollIntoView(node);
			if (!OnFocusItem(node)) {
				// The container exists once the scroll has been laid out
				Dispatcher.UIThread.Post(() => OnFocusItem(node), DispatcherPriority.Loaded);
			}
		}

		public void ScrollIntoView(SharpTreeNode node)
		{
			if (node == null)
				throw new ArgumentNullException("node");
			doNotScrollOnExpanding = true;
			foreach (SharpTreeNode ancestor in node.Ancestors())
				ancestor.IsExpanded = true;
			doNotScrollOnExpanding = false;
			listBox.ScrollIntoView(node);
		}

		bool OnFocusItem(SharpTreeNode node)
		{
			int index = flattener?.IndexOf(node) ?? -1;
			var element = index < 0 ? null : listBox.ContainerFromIndex(index);
			if (element != null) {
				element.Focus();
				return true;
			}
			return false;
		}

		public void OnSelectionChanged(SelectionChangedEventArgs e)
		{
			if (e.Source != listBox)
				return;
			foreach (SharpTreeNode node in e.RemovedItems) {
				node.IsSelected = false;
			}
			foreach (SharpTreeNode node in e.AddedItems) {
				node.IsSelected = true;
			}
		}

		public IEnumerable<SharpTreeNode> GetTopLevelSelection()
		{
			var selection = listBox.SelectedItems.OfType<SharpTreeNode>().ToHashSet();
			return selection.Where(item => item.Ancestors().All(a => !selection.Contains(a)));
		}

		public void SetSelectedNodes(IEnumerable<SharpTreeNode> nodes)
		{
			using (listBox.Selection.BatchUpdate()) {
				listBox.Selection.Clear();
				foreach (var node in nodes) {
					int index = flattener?.IndexOf(node) ?? -1;
					if (index >= 0)
						listBox.Selection.Select(index);
				}
			}
		}
	}
}
