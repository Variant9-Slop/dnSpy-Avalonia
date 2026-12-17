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
using System.ComponentModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Tabs;

namespace dnSpy.Tabs {
	sealed class TabItemImpl : TabItem {
		internal ITabContent TabContent => tabContent;
		readonly ITabContent tabContent;

		public bool IsActive {
			get => isActive;
			set {
				if (isActive != value) {
					isActive = value;
					PseudoClasses.Set(":active", value);
					if (Header is TheHeader hdr)
						hdr.IsActiveChanged();
				}
			}
		}
		bool isActive;

		internal sealed class TheHeader : ViewModelBase {
			readonly TabItemImpl impl;

			public bool IsSelected {
				get => isSelected;
				set {
					if (isSelected != value) {
						isSelected = value;
						OnPropertyChanged(nameof(IsSelected));
					}
				}
			}
			bool isSelected;

			public bool IsActive => impl.IsActive;
			internal void IsActiveChanged() => OnPropertyChanged(nameof(IsActive));

			public object? ToolTip => impl.tabContent.ToolTip;
			public string? Header => impl.tabContent.Title;
			public ICommand CloseCommand => new RelayCommand(a => impl.Close(), a => impl.CanClose);

			public TheHeader(TabItemImpl impl) {
				this.impl = impl;
				isSelected = impl.IsSelected;
			}

			internal void TabContentPropertyChanged(string? propName) {
				if (propName == nameof(ITabContent.ToolTip))
					OnPropertyChanged(nameof(ToolTip));
				else if (propName == nameof(ITabContent.Title))
					OnPropertyChanged(nameof(Header));
			}
		}

		internal TabGroup Owner {
			get => tabGroup;
			set => tabGroup = value;
		}
		TabGroup tabGroup;

		readonly TheHeader theHeader;

		// The tab control shows the selected item's content outside of the item, so routed events from the content
		// don't reach the item. These events are raised for focus changes in the item and in its content.
		internal event EventHandler<FocusChangedEventArgs>? GotKeyboardFocus;
		internal event EventHandler<FocusChangedEventArgs>? LostKeyboardFocus;
		Control? contentElement;

		public TabItemImpl(TabGroup tabGroup, ITabContent tabContent, object? objStyle) {
			this.tabGroup = tabGroup;
			this.tabContent = tabContent;
			Content = tabContent.UIObject;
			theHeader = new TheHeader(this);
			DataContext = theHeader;
			Header = theHeader;
			DragDrop.SetAllowDrop(this, true);
			AddFocusHandlers(this);
			GotKeyboardFocus += GotKeyboardFocus2;
			LostKeyboardFocus += LostKeyboardFocus2;
			this.SetStyle(objStyle ?? "FileTabGroupTabItemStyle");
			AddEvents();
		}

		// The keyboard focus is in the item or in its content
		internal bool HasKeyboardFocusWithin => IsKeyboardFocusWithin || contentElement?.IsKeyboardFocusWithin == true;

		void AddFocusHandlers(Control control) {
			control.AddHandler(GotFocusEvent, OnGotFocusWithin, RoutingStrategies.Bubble, true);
			control.AddHandler(LostFocusEvent, OnLostFocusWithin, RoutingStrategies.Bubble, true);
		}

		void RemoveFocusHandlers(Control control) {
			control.RemoveHandler(GotFocusEvent, OnGotFocusWithin);
			control.RemoveHandler(LostFocusEvent, OnLostFocusWithin);
		}

		void OnGotFocusWithin(object? sender, FocusChangedEventArgs e) => GotKeyboardFocus?.Invoke(this, e);
		void OnLostFocusWithin(object? sender, FocusChangedEventArgs e) => LostKeyboardFocus?.Invoke(this, e);

		void Content_PointerPressed(object? sender, PointerPressedEventArgs e) => OnPointerPressed(e, fromContent: true);

		protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) {
			base.OnPropertyChanged(change);
			if (change.Property == ContentProperty) {
				if (contentElement is not null) {
					RemoveFocusHandlers(contentElement);
					contentElement.RemoveHandler(PointerPressedEvent, Content_PointerPressed);
				}
				contentElement = change.NewValue as Control;
				if (contentElement is not null) {
					AddFocusHandlers(contentElement);
					contentElement.AddHandler(PointerPressedEvent, Content_PointerPressed, RoutingStrategies.Bubble);
				}
			}
			else if (change.Property == IsSelectedProperty) {
				theHeader.IsSelected = IsSelected;
				tabContent.OnVisibilityChanged(IsSelected ? TabContentVisibilityEvent.Visible : TabContentVisibilityEvent.Hidden);
			}
		}

		protected override void OnPointerPressed(PointerPressedEventArgs e) {
			base.OnPointerPressed(e);
			OnPointerPressed(e, fromContent: false);
		}

		void OnPointerPressed(PointerPressedEventArgs e, bool fromContent) {
			if (!e.Handled) {
				if (!fromContent && e.Properties.PointerUpdateKind == PointerUpdateKind.MiddleButtonPressed)
					Owner.Close(this);
				else
					tabGroup.SetFocus(TabContent);
				e.Handled = true;
				return;
			}
		}

		void GotKeyboardFocus2(object? sender, FocusChangedEventArgs e) =>
			tabContent.OnVisibilityChanged(TabContentVisibilityEvent.GotKeyboardFocus);

		void LostKeyboardFocus2(object? sender, FocusChangedEventArgs e) =>
			tabContent.OnVisibilityChanged(TabContentVisibilityEvent.LostKeyboardFocus);

		bool CanClose => true;
		void Close() => tabGroup.Close(this);

		internal void Dispose() {
			Content = null;
			RemoveEvents();
		}

		void AddEvents() {
			if (tabContent is INotifyPropertyChanged npc)
				npc.PropertyChanged += TabContent_PropertyChanged;
		}

		void RemoveEvents() {
			if (tabContent is INotifyPropertyChanged npc)
				npc.PropertyChanged -= TabContent_PropertyChanged;
		}

		void TabContent_PropertyChanged(object? sender, PropertyChangedEventArgs e) {
			theHeader.TabContentPropertyChanged(e.PropertyName);
			if (e.PropertyName == nameof(tabContent.UIObject))
				Content = tabContent.UIObject;
		}
	}
}
