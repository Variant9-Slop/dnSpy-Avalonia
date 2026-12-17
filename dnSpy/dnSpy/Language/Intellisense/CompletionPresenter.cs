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
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using dnSpy.Contracts.Language.Intellisense;
using dnSpy.Contracts.Language.Intellisense.Classification;
using dnSpy.Controls;
using dnSpy.Properties;
using dnSpy.Text;
using dnSpy.Text.Editor;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Language.Intellisense {
	sealed class CompletionPresenter : IPopupIntellisensePresenter, IIntellisenseCommandTarget, IMouseProcessor, INotifyPropertyChanged {
		Control IPopupIntellisensePresenter.SurfaceElement => control;
		PopupStyles IPopupIntellisensePresenter.PopupStyles => PopupStyles.None;
		string IPopupIntellisensePresenter.SpaceReservationManagerName => IntellisenseSpaceReservationManagerNames.CompletionSpaceReservationManagerName;
		IIntellisenseSession IIntellisensePresenter.Session => session;
		event EventHandler? IPopupIntellisensePresenter.SurfaceElementChanged { add { } remove { } }
		event EventHandler<ValueChangedEventArgs<PopupStyles>>? IPopupIntellisensePresenter.PopupStylesChanged { add { } remove { } }
		public event EventHandler? PresentationSpanChanged;

		public ITrackingSpan? PresentationSpan {
			get => presentationSpan;
			private set {
				if (!TrackingSpanHelpers.IsSameTrackingSpan(presentationSpan, value)) {
					presentationSpan = value;
					PresentationSpanChanged?.Invoke(this, EventArgs.Empty);
				}
			}
		}
		ITrackingSpan? presentationSpan;

		double IPopupIntellisensePresenter.Opacity {
			get => control.Opacity;
			set {
				control.Opacity = value;
				if (value != 1)
					HideToolTip();
				else if (!toolTipTimer.IsEnabled)
					DelayShowToolTip();
			}
		}

		readonly ICompletionSession session;
		readonly ICompletionTextElementProvider completionTextElementProvider;
		readonly Lazy<IUIElementProvider<Completion, ICompletionSession>, IOrderableContentTypeMetadata>[] completionUIElementProviders;
		readonly CompletionPresenterControl control;
		readonly List<FilterVM> filters;
		readonly IAvaloniaTextView? wpfTextView;
		readonly DispatcherTimer toolTipTimer;
		readonly Popup toolTipPopup;
		readonly LayoutTransformControl toolTipPopupChild;
		ToolTip? toolTip;
		CompletionVM? toolTipCompletionVM;
		double oldZoomLevel = double.NaN;

		public object Filters => filters;
		public bool HasFilters => filters.Count > 1;
		public event PropertyChangedEventHandler? PropertyChanged;

		const double defaultMaxHeight = 200;
		const double defaultMinWidth = 150;
		const double toolTipDelayMilliSeconds = 250;

		public CompletionPresenter(ICompletionSession session, ICompletionTextElementProvider completionTextElementProvider, Lazy<IUIElementProvider<Completion, ICompletionSession>, IOrderableContentTypeMetadata>[] completionUIElementProviders) {
			this.session = session ?? throw new ArgumentNullException(nameof(session));
			this.completionTextElementProvider = completionTextElementProvider ?? throw new ArgumentNullException(nameof(completionTextElementProvider));
			this.completionUIElementProviders = completionUIElementProviders ?? throw new ArgumentNullException(nameof(completionUIElementProviders));
			control = new CompletionPresenterControl { DataContext = this };
			filters = new List<FilterVM>();
			control.MinWidth = defaultMinWidth;
			control.completionsListBox.MaxHeight = defaultMaxHeight;
			session.SelectedCompletionSetChanged += CompletionSession_SelectedCompletionSetChanged;
			session.Dismissed += CompletionSession_Dismissed;
			session.TextView.LostAggregateFocus += TextView_LostAggregateFocus;
			session.TextView.TextBuffer.ChangedLowPriority += TextBuffer_ChangedLowPriority;
			wpfTextView = session.TextView as IAvaloniaTextView;
			Debug2.Assert(wpfTextView is not null);
			if (wpfTextView is not null)
				wpfTextView.VisualElement.AddHandler(InputElement.KeyDownEvent, VisualElement_PreviewKeyDown, RoutingStrategies.Tunnel);
			session.TextView.LayoutChanged += TextView_LayoutChanged;
			control.completionsListBox.SelectionChanged += CompletionsListBox_SelectionChanged;
			control.completionsListBox.Loaded += CompletionsListBox_Loaded;
			control.completionsListBox.AddHandler(InputElement.PointerPressedEvent, CompletionsListBox_PreviewMouseDown, RoutingStrategies.Tunnel);
			control.completionsListBox.AddHandler(InputElement.PointerReleasedEvent, CompletionsListBox_PreviewMouseUp, RoutingStrategies.Tunnel);
			control.completionsListBox.PointerExited += CompletionsListBox_MouseLeave;
			control.completionsListBox.DoubleTapped += CompletionsListBox_MouseDoubleClick;
			control.SizeChanged += Control_SizeChanged;
			control.AddHandler(InputElement.GotFocusEvent, Control_GotKeyboardFocus, RoutingStrategies.Bubble, true);

			// Offsets are relative to the top right corner of the control
			toolTipPopup = new Popup {
				Placement = PlacementMode.AnchorAndGravity,
				PlacementAnchor = PopupAnchor.TopRight,
				PlacementGravity = PopupGravity.BottomRight,
				IsVisible = false,
			};
			toolTipPopupChild = new LayoutTransformControl();

			toolTipTimer = new DispatcherTimer(DispatcherPriority.Background);
			toolTipTimer.Tick += ToolTipTimer_Tick;
			toolTipTimer.Interval = TimeSpan.FromMilliseconds(toolTipDelayMilliSeconds);

			UpdateSelectedCompletion();
			UpdateFilterCollection();
		}

		void CompletionsListBox_MouseDoubleClick(object? sender, TappedEventArgs e) {
			var item = control.completionsListBox.SelectedItem as CompletionVM;
			if (item is null)
				return;
			var listboxItem = control.completionsListBox.ContainerFromItem(item) as ListBoxItem;
			if (listboxItem is null || !listboxItem.IsEffectivelyVisible)
				return;
			if (!listboxItem.IsPointerOver)
				return;
			if (item.Completion != session.SelectedCompletionSet?.SelectionStatus.Completion)
				return;
			session.Commit();
		}

		void TextView_LayoutChanged(object? sender, TextViewLayoutChangedEventArgs e) {
			if (wpfTextView is not null && oldZoomLevel != wpfTextView.ZoomLevel) {
				oldZoomLevel = wpfTextView.ZoomLevel;
				HideToolTip();
			}
			if (e.HorizontalTranslation || e.VerticalTranslation)
				HideToolTip();
		}

		void ToolTipTimer_Tick(object? sender, EventArgs e) {
			toolTipTimer.Stop();
			if (session.IsDismissed)
				return;
			ShowToolTip();
		}

		void DelayShowToolTip() {
			toolTipTimer.Stop();
			HideToolTip();
			if (session.IsDismissed)
				return;
			toolTipTimer.Start();
		}

		void ShowToolTip() {
			if (session.IsDismissed)
				return;
			var completionVM = control.completionsListBox.SelectedItem as CompletionVM;
			if (completionVM == toolTipCompletionVM)
				return;
			HideToolTip();
			if (completionVM is null)
				return;
			var container = control.completionsListBox.ContainerFromItem(completionVM) as ListBoxItem;
			if (container is null || !container.IsEffectivelyVisible)
				return;
			var toolTipElem = TryGetToolTipUIElement(completionVM);
			if (toolTipElem is null)
				return;

			// When the tooltip was reused, it was empty every other time, so always create a new one.
			toolTip = new ToolTip();
			toolTip.Classes.Add("CompletionToolTip");

			// There's a scrollbar; place the tooltip to the right of the main control and not the ListBoxItem.
			// Popup offsets are in window units and the control is zoomed like the text view.
			var pointRelativeToControl = container.TranslatePoint(new Point(0, 0), control) ?? default;
			SetToolTipPopupParent(control);
			toolTipPopup.VerticalOffset = pointRelativeToControl.Y * ZoomScale;
			toolTipPopup.PlacementTarget = control;
			toolTip.Content = toolTipElem;
			toolTipPopupChild.Child = toolTip;
			toolTipPopup.Child = toolTipPopupChild;
			PopupHelper.SetScaleTransform(wpfTextView, toolTipPopupChild);
			toolTipCompletionVM = completionVM;
			toolTipPopup.IsVisible = true;
			toolTipPopup.IsOpen = true;
		}

		double ZoomScale => (wpfTextView?.ZoomLevel ?? 100) / 100;

		// Avalonia styles a popup's content only when the popup is in the logical tree, so the control is its parent while it's open
		void SetToolTipPopupParent(Control? parent) {
			((ISetLogicalParent)toolTipPopup).SetParent(null);
			if (parent is not null)
				((ISetLogicalParent)toolTipPopup).SetParent(parent);
		}

		Control? TryGetToolTipUIElement(CompletionVM completionVM) {
			if (completionVM is null)
				return null;

			var description = completionVM.Completion.Description;
			if (string2.IsNullOrEmpty(description))
				return null;

			var contentType = session.TextView.TextDataModel.ContentType;
			foreach (var provider in completionUIElementProviders) {
				if (!contentType.IsOfAnyType(provider.Metadata.ContentTypes))
					continue;
				var elem = provider.Value.GetUIElement(completionVM.Completion, session, UIElementType.Tooltip);
				if (elem is not null)
					return elem;
			}

			return CreateDefaultToolTipUIElement(description);
		}

		Control? CreateDefaultToolTipUIElement(string description) {
			Debug.Assert(!string2.IsNullOrEmpty(description));
			if (string2.IsNullOrEmpty(description))
				return null;

			var screen = new Screen(wpfTextView?.VisualElement);
			var screenWidth = screen.IsValid ? screen.DisplayRect.Width : double.PositiveInfinity;
			var maxWidth = screenWidth * 0.4;

			return new TextBlock {
				Text = description,
				MaxWidth = maxWidth,
				TextWrapping = TextWrapping.Wrap,
			};
		}

		void HideToolTip() {
			if (toolTip is null)
				return;
			toolTipPopup.IsOpen = false;
			toolTipPopup.IsVisible = false;
			toolTip.Content = null;
			toolTipPopupChild.Child = null;
			toolTipPopup.Child = null;
			toolTipPopup.PlacementTarget = null;
			SetToolTipPopupParent(null);
			toolTip = null;
			toolTipCompletionVM = null;
		}

		// Hack needed so we can give back keyboard focus to the text view as fast as possible. We delay
		// this if the user uses the mouse, else we do it immediately. If we don't do it immediately,
		// we'll miss typed characters if the user types fast (the listbox gets the typed chars).
		bool isMouseSelection;
		void CompletionsListBox_PreviewMouseDown(object? sender, PointerPressedEventArgs e) => isMouseSelection = true;
		void CompletionsListBox_PreviewMouseUp(object? sender, PointerReleasedEventArgs e) => isMouseSelection = false;
		void CompletionsListBox_MouseLeave(object? sender, PointerEventArgs e) => isMouseSelection = false;

		void CompletionsListBox_Loaded(object? sender, RoutedEventArgs e) {
			control.completionsListBox.Loaded -= CompletionsListBox_Loaded;
			if (AreContainersGenerated)
				InitializeLoaded();
			else
				control.completionsListBox.LayoutUpdated += CompletionsListBox_LayoutUpdated;
		}

		// The list box creates the containers of the visible items when it's measured
		bool AreContainersGenerated => control.completionsListBox.ItemCount == 0 || control.completionsListBox.GetRealizedContainers().Any();

		void CompletionsListBox_LayoutUpdated(object? sender, EventArgs e) {
			if (AreContainersGenerated) {
				control.completionsListBox.LayoutUpdated -= CompletionsListBox_LayoutUpdated;
				InitializeLoaded();
			}
		}

		void InitializeLoaded() {
			UpdateSelectedItem();
			var item = control.completionsListBox.SelectedItem;
			if (item is null && control.completionsListBox.Items.Count > 0)
				item = control.completionsListBox.Items[0];
			var scrollViewer = WpfUtils.TryGetScrollViewer(control.completionsListBox);
			if (item is not null && scrollViewer is not null) {
				var lbItem = control.completionsListBox.ContainerFromItem(item) as ListBoxItem;
				Debug2.Assert(lbItem is not null);
				lbItem.Measure(Size.Infinity);
				var itemHeight = lbItem.DesiredSize.Height;
				double maxHeight = itemHeight * 9;
				var borderThickness = control.completionsListBox.BorderThickness;
				maxHeight += borderThickness.Top + borderThickness.Bottom;
				if (maxHeight > 50)
					control.completionsListBox.MaxHeight = maxHeight;
			}

			if (scrollViewer is not null) {
				if (scrollViewer.Viewport.Height != 0)
					UpdateSelectedItem();
				else {
					Dispatcher.UIThread.Post(() => {
						UpdateSelectedItem(true);
					}, DispatcherPriority.Render);
				}
			}
		}

		// Make sure the text view gets focus again whenever the listbox gets focus
		void Control_GotKeyboardFocus(object? sender, FocusChangedEventArgs e) {
			if (!isMouseSelection)
				(session.TextView as IAvaloniaTextView)?.VisualElement.Focus();
			else
				Dispatcher.UIThread.Post(() => (session.TextView as IAvaloniaTextView)?.VisualElement.Focus(), DispatcherPriority.Background);
		}

		void Control_SizeChanged(object? sender, SizeChangedEventArgs e) {
			// Prevent the control from getting thinner when pressing PageUp/Down
			if (control.MinWidth != e.NewSize.Width)
				control.MinWidth = e.NewSize.Width;

			HideToolTip();
		}

		void VisualElement_PreviewKeyDown(object? sender, KeyEventArgs e) {
			if (e.Handled)
				return;
			if (e.KeyModifiers != KeyModifiers.Alt)
				return;
			var accessKey = GetAccessKey(e.Key);
			if (accessKey is null)
				return;
			foreach (var filter in filters) {
				if (StringComparer.OrdinalIgnoreCase.Equals(filter.AccessKey, accessKey)) {
					filter.IsChecked = !filter.IsChecked;
					e.Handled = true;
					return;
				}
			}
		}

		static string? GetAccessKey(Key key) {
			switch (key) {
			case Key.A: return "A";
			case Key.B: return "B";
			case Key.C: return "C";
			case Key.D: return "D";
			case Key.E: return "E";
			case Key.F: return "F";
			case Key.G: return "G";
			case Key.H: return "H";
			case Key.I: return "I";
			case Key.J: return "J";
			case Key.K: return "K";
			case Key.L: return "L";
			case Key.M: return "M";
			case Key.N: return "N";
			case Key.O: return "O";
			case Key.P: return "P";
			case Key.Q: return "Q";
			case Key.R: return "R";
			case Key.S: return "S";
			case Key.T: return "T";
			case Key.U: return "U";
			case Key.V: return "V";
			case Key.W: return "W";
			case Key.X: return "X";
			case Key.Y: return "Y";
			case Key.Z: return "Z";
			default: return null;
			}
		}

		void TextBuffer_ChangedLowPriority(object? sender, TextContentChangedEventArgs e) => Refilter();

		void Refilter() {
			if (!session.IsDismissed) {
				session.Filter();
				session.Match();
				// Filter() could've scrolled the selected item out of view (less items are shown but
				// it keeps the old viewport Y offset), and Match() could've selected the same item again
				// (i.e., no CurrentCompletionChanged event) which could result in the item being out of
				// view. Fix that by always making sure it's visible after Filter() + Match().
				UpdateSelectedItem();
			}
		}

		void CompletionsListBox_SelectionChanged(object? sender, SelectionChangedEventArgs e) {
			if (e.AddedItems is null || e.AddedItems.Count < 1)
				return;
			Debug.Assert(e.AddedItems.Count == 1);
			var completionSet = session.SelectedCompletionSet;
			if (completionSet is null)
				return;
			var newCompletion = e.AddedItems[0] as CompletionVM;
			Debug2.Assert(newCompletion is not null);
			if (newCompletion is null)
				return;
			if (completionSet.SelectionStatus.Completion == newCompletion.Completion)
				return;
			bool validItem = completionSet.Completions.Contains(newCompletion.Completion);
			Debug.Assert(validItem);
			if (!validItem)
				return;
			completionSet.SelectionStatus = new CompletionSelectionStatus(newCompletion.Completion, isSelected: true, isUnique: true);
		}

		bool IIntellisenseCommandTarget.ExecuteKeyboardCommand(IntellisenseKeyboardCommand command) {
			switch (command) {
			case IntellisenseKeyboardCommand.Up:
				MoveUpDown(true);
				return true;

			case IntellisenseKeyboardCommand.Down:
				MoveUpDown(false);
				return true;

			case IntellisenseKeyboardCommand.PageUp:
				PageUpDown(true);
				return true;

			case IntellisenseKeyboardCommand.PageDown:
				PageUpDown(false);
				return true;

			case IntellisenseKeyboardCommand.Escape:
				session.Dismiss();
				return true;

			case IntellisenseKeyboardCommand.Enter:
				if (session.SelectedCompletionSet?.SelectionStatus.IsSelected == true) {
					session.Commit();
					return true;
				}
				return false;

			case IntellisenseKeyboardCommand.TopLine:
				WpfUtils.ScrollToTop(control.completionsListBox);
				return true;

			case IntellisenseKeyboardCommand.BottomLine:
				WpfUtils.ScrollToBottom(control.completionsListBox);
				return true;

			case IntellisenseKeyboardCommand.Home:
			case IntellisenseKeyboardCommand.End:
			case IntellisenseKeyboardCommand.IncreaseFilterLevel:
			case IntellisenseKeyboardCommand.DecreaseFilterLevel:
			default:
				return false;
			}
		}

		void MoveUpDown(bool up) => MoveUpDown(up ? -1 : 1, true);

		void PageUpDown(bool up) {
			const int defaultValue = 9;
			var items = WpfUtils.GetItemsPerPage(control.completionsListBox, defaultValue);
			MoveUpDown(up ? -items : items, false);
		}

		void MoveUpDown(int count, bool mustBeSelected) {
			if (!(session.SelectedCompletionSet?.Completions is IList<Completion> coll))
				return;
			int index = coll.IndexOf(session.SelectedCompletionSet.SelectionStatus.Completion);
			if (index < 0)
				index = 0;
			if (!mustBeSelected || session.SelectedCompletionSet.SelectionStatus.IsSelected)
				index = index + count;
			if (index < 0)
				index = 0;
			else if (index >= coll.Count)
				index = coll.Count - 1;
			var newItem = (uint)index >= (uint)coll.Count ? null : coll[index];

			ignoreScrollIntoView = true;
			try {
				control.completionsListBox.SelectedItem = GetExistingCompletionVM(newItem);
			}
			finally {
				ignoreScrollIntoView = false;
			}

			session.SelectedCompletionSet.SelectionStatus = new CompletionSelectionStatus(newItem, isSelected: true, isUnique: true);
			ScrollSelectedItemIntoView(false);
		}

		bool ignoreScrollIntoView;
		void ScrollSelectedItemIntoView(bool center) {
			if (!ignoreScrollIntoView)
				WpfUtils.ScrollSelectedItemIntoView(control.completionsListBox, center);
		}

		void TextView_LostAggregateFocus(object? sender, EventArgs e) => session.Dismiss();
		void CompletionSession_SelectedCompletionSetChanged(object? sender, ValueChangedEventArgs<CompletionSet> e) {
			UpdateSelectedCompletion();
			UpdateFilterCollection();
		}

		void UpdateFilterCollection() {
			var filterCompletionSet = session.SelectedCompletionSet as DsCompletionSet;
			DisposeFilters();
			if (filterCompletionSet is not null) {
				var completionSetFilters = filterCompletionSet.Filters;
				if (completionSetFilters is not null) {
					foreach (var filter in completionSetFilters)
						filters.Add(new FilterVM(filter, this, filter.ImageReference));
				}
			}
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Filters)));
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasFilters)));
		}

		void DisposeFilters() {
			foreach (var filter in filters)
				filter.Dispose();
			filters.Clear();
		}

		internal void OnIsCheckedChanged(FilterVM filterVM) {
			// Prevent the control from shrinking in size. That will make clicking with
			// the mouse much more difficult.
			if (filters.Any(a => a.IsChecked))
				control.MinHeight = control.Bounds.Height;
			else
				control.MinHeight = 0;
			Refilter();
		}

		void UpdateSelectedCompletion() {
			var completionSet = session.SelectedCompletionSet;
			RegisterCompletionSetEvents(completionSet);
			control.completionsListBox.ItemsSource = RecreateCompletionCollectionVM(completionSet?.Completions);
			UpdateSelectedItem();
		}

		CompletionCollectionVM? RecreateCompletionCollectionVM(IList<Completion>? completions) {
			completionCollectionVM?.Dispose();
			completionCollectionVM = null;
			if (completions is null)
				return null;
			completionCollectionVM = new CompletionCollectionVM(completions);
			return completionCollectionVM;
		}
		CompletionCollectionVM? completionCollectionVM;

		CompletionVM? GetExistingCompletionVM(Completion? completion) {
			if (completion is null)
				return null;
			var vm = CompletionVM.TryGet(completion);
			Debug2.Assert(vm is not null);
			return vm;
		}

		void UpdateSelectedItem(bool? forceCenter = null) {
			PresentationSpan = currentCompletionSet?.ApplicableTo;
			if (currentCompletionSet is null)
				control.completionsListBox.SelectedItem = null;
			else {
				control.completionsListBox.SelectedItem = GetExistingCompletionVM(currentCompletionSet.SelectionStatus.Completion);
				ScrollSelectedItemIntoView(forceCenter ?? !control.IsKeyboardFocusWithin);
				if (!currentCompletionSet.SelectionStatus.IsSelected)
					control.completionsListBox.SelectedItem = null;
			}
			DelayShowToolTip();
		}

		void CompletionSet_SelectionStatusChanged(object? sender, ValueChangedEventArgs<CompletionSelectionStatus> e) {
			Debug.Assert(currentCompletionSet == sender);
			UpdateSelectedItem();
		}

		CompletionSet? currentCompletionSet;
		void RegisterCompletionSetEvents(CompletionSet completionSet) {
			UnregisterCompletionSetEvents();
			Debug2.Assert(currentCompletionSet is null);
			currentCompletionSet = completionSet;
			if (completionSet is not null)
				completionSet.SelectionStatusChanged += CompletionSet_SelectionStatusChanged;
		}

		void UnregisterCompletionSetEvents() {
			if (currentCompletionSet is not null) {
				currentCompletionSet.SelectionStatusChanged -= CompletionSet_SelectionStatusChanged;
				currentCompletionSet = null;
			}
		}

		void CompletionSession_Dismissed(object? sender, EventArgs e) {
			UnregisterCompletionSetEvents();
			DisposeFilters();
			toolTipTimer.Stop();
			toolTipTimer.Tick -= ToolTipTimer_Tick;
			HideToolTip();
			session.SelectedCompletionSetChanged -= CompletionSession_SelectedCompletionSetChanged;
			session.Dismissed -= CompletionSession_Dismissed;
			session.TextView.LostAggregateFocus -= TextView_LostAggregateFocus;
			session.TextView.TextBuffer.ChangedLowPriority -= TextBuffer_ChangedLowPriority;
			control.completionsListBox.SelectionChanged -= CompletionsListBox_SelectionChanged;
			control.completionsListBox.Loaded -= CompletionsListBox_Loaded;
			control.completionsListBox.RemoveHandler(InputElement.PointerPressedEvent, CompletionsListBox_PreviewMouseDown);
			control.completionsListBox.RemoveHandler(InputElement.PointerReleasedEvent, CompletionsListBox_PreviewMouseUp);
			control.completionsListBox.PointerExited -= CompletionsListBox_MouseLeave;
			control.completionsListBox.DoubleTapped -= CompletionsListBox_MouseDoubleClick;
			control.completionsListBox.LayoutUpdated -= CompletionsListBox_LayoutUpdated;
			control.SizeChanged -= Control_SizeChanged;
			control.RemoveHandler(InputElement.GotFocusEvent, Control_GotKeyboardFocus);
			if (wpfTextView is not null)
				wpfTextView.VisualElement.RemoveHandler(InputElement.KeyDownEvent, VisualElement_PreviewKeyDown);
			session.TextView.LayoutChanged -= TextView_LayoutChanged;
			completionTextElementProvider.Dispose();
			control.completionsListBox.ItemsSource = null;
			completionCollectionVM?.Dispose();
			completionCollectionVM = null;
		}

		public Control? GetDisplayText(CompletionVM vm) => CreateFrameworkElement(vm.Completion, CompletionClassifierKind.DisplayText);

		public Control? GetSuffix(CompletionVM vm) {
			var completion = vm.Completion;
			if (string2.IsNullOrEmpty((completion as DsCompletion)?.Suffix))
				return null;
			var elem = CreateFrameworkElement(completion, CompletionClassifierKind.Suffix);
			if (elem is not null)
				elem.Margin = new Thickness(5, 0, 2, 0);
			return elem;
		}

		Control? CreateFrameworkElement(Completion completion, CompletionClassifierKind kind) {
			if (completion is null)
				throw new ArgumentNullException(nameof(completion));
			if (session.IsDismissed)
				return null;
			var completionSet = session.SelectedCompletionSet;
			if (completionSet is null)
				return null;
			Debug.Assert(completionSet.Completions.Contains(completion));
			const bool colorize = true;
			return completionTextElementProvider.Create(completionSet, completion, kind, colorize);
		}

		public string? GetToolTip(FilterVM filterVM) {
			if (filterVM is null)
				throw new ArgumentNullException(nameof(filterVM));
			if (session.IsDismissed)
				return null;
			var toolTip = filterVM.ToolTip;
			var accessKey = filterVM.AccessKey;
			if (string2.IsNullOrEmpty(toolTip))
				return null;
			if (!string2.IsNullOrEmpty(accessKey))
				return $"{toolTip} ({string.Format(dnSpy_Resources.ShortCutKeyAltPlusAnyKey, accessKey.ToUpper())})";
			return toolTip;
		}

		// Windows' default number of lines per wheel notch; Avalonia doesn't expose the system setting
		static int GetScrollWheelLines() => 3;

		// Delta is 1.0 per wheel notch. Touchpads and smooth scrolling wheels send fractions of a notch: they're
		// added up until there's a whole line.
		void IMouseProcessor.PostprocessMouseWheel(PointerWheelEventArgs e) {
			if (e.Handled)
				return;
			if (e.KeyModifiers != KeyModifiers.None)
				return;
			if (e.Delta.Y == 0)
				return;

			if ((wheelScrollLines < 0) != (e.Delta.Y < 0))
				wheelScrollLines = 0;
			wheelScrollLines += e.Delta.Y * GetScrollWheelLines();
			int lines = (int)wheelScrollLines;
			wheelScrollLines -= lines;
			if (lines != 0)
				WpfUtils.Scroll(control.completionsListBox, lines);
			e.Handled = true;
		}
		double wheelScrollLines;

		void IMouseProcessor.PreprocessMouseLeftButtonDown(PointerPressedEventArgs e) { }
		void IMouseProcessor.PostprocessMouseLeftButtonDown(PointerPressedEventArgs e) { }
		void IMouseProcessor.PreprocessMouseRightButtonDown(PointerPressedEventArgs e) { }
		void IMouseProcessor.PostprocessMouseRightButtonDown(PointerPressedEventArgs e) { }
		void IMouseProcessor.PreprocessMouseLeftButtonUp(PointerEventArgs e) { }
		void IMouseProcessor.PostprocessMouseLeftButtonUp(PointerEventArgs e) { }
		void IMouseProcessor.PreprocessMouseRightButtonUp(PointerEventArgs e) { }
		void IMouseProcessor.PostprocessMouseRightButtonUp(PointerEventArgs e) { }
		void IMouseProcessor.PreprocessMouseUp(PointerEventArgs e) { }
		void IMouseProcessor.PostprocessMouseUp(PointerEventArgs e) { }
		void IMouseProcessor.PreprocessMouseDown(PointerPressedEventArgs e) { }
		void IMouseProcessor.PostprocessMouseDown(PointerPressedEventArgs e) { }
		void IMouseProcessor.PreprocessMouseMove(PointerEventArgs e) { }
		void IMouseProcessor.PostprocessMouseMove(PointerEventArgs e) { }
		void IMouseProcessor.PreprocessMouseWheel(PointerWheelEventArgs e) { }
		void IMouseProcessor.PreprocessMouseEnter(PointerEventArgs e) { }
		void IMouseProcessor.PostprocessMouseEnter(PointerEventArgs e) { }
		void IMouseProcessor.PreprocessMouseLeave(PointerEventArgs e) { }
		void IMouseProcessor.PostprocessMouseLeave(PointerEventArgs e) { }
		void IMouseProcessor.PreprocessDragLeave(DragEventArgs e) { }
		void IMouseProcessor.PostprocessDragLeave(DragEventArgs e) { }
		void IMouseProcessor.PreprocessDragOver(DragEventArgs e) { }
		void IMouseProcessor.PostprocessDragOver(DragEventArgs e) { }
		void IMouseProcessor.PreprocessDragEnter(DragEventArgs e) { }
		void IMouseProcessor.PostprocessDragEnter(DragEventArgs e) { }
		void IMouseProcessor.PreprocessDrop(DragEventArgs e) { }
		void IMouseProcessor.PostprocessDrop(DragEventArgs e) { }
	}
}
