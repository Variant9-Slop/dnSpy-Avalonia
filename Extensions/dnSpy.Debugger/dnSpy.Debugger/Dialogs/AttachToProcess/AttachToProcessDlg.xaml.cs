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
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Threading;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Debugger.Dialogs.AttachToProcess {
	sealed partial class AttachToProcessDlg : Contracts.Controls.WindowBase {
		public AttachToProcessDlg() {
			InitializeComponent();
			DataContextChanged += (s, e) => {
				if (DataContext is AttachToProcessVM vm) {
					vm.PropertyChanged += AttachToProcessVM_PropertyChanged;
					vm.AllItems.CollectionChanged += AllItems_CollectionChanged;
					ControlCommands.AddFocusHandler(this, FocusCommandId.Copy, new RelayCommand(
						a => vm.Copy(vm.Sort(listView.SelectedItems!.OfType<ProgramVM>()).ToArray()),
						a => listView.SelectedItems!.Count != 0));
				}
			};
			ControlCommands.AddKey(this, new RelayCommand(a => FocusSearchtextBox()), KeyModifiers.Control, Key.F);
			ControlCommands.AddKey(this, new RelayCommand(a => FocusSearchtextBox()), KeyModifiers.Control, Key.E);
		}

		protected override void OnClosed(EventArgs e) {
			progressBar.IsIndeterminate = false;
			base.OnClosed(e);
		}

		void FocusSearchtextBox() {
			searchTextBox.Focus();
			searchTextBox.SelectAll();
		}

		void AllItems_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) {
			if (e.NewItems is null)
				return;
			var vm = DataContext as AttachToProcessVM;
			if (vm is null || vm.AllItems.Count != 1)
				return;
			FocusListViewElement();
		}

		void FocusListViewElement() {
			var vm = DataContext as AttachToProcessVM;
			if (vm is null || vm.AllItems.Count == 0)
				return;
			var obj = vm.AllItems[0];
			listView.SelectedItem = obj;
			SetFocus(listView, obj, DispatcherPriority.Background);
		}

		protected override void OnOpened(EventArgs e) {
			base.OnOpened(e);
			listView.Focus();
			var vm = DataContext as AttachToProcessVM;
			if (listView.SelectedItem is null && vm is not null && vm.AllItems.Count > 0)
				FocusListViewElement();
		}

		void AttachToProcessVM_PropertyChanged(object? sender, PropertyChangedEventArgs e) {
			if (e.PropertyName == nameof(AttachToProcessVM.IsRefreshing)) {
				// Make sure Refresh button gets updated
				CommandRequery.Raise();
			}
		}

		void ListView_MouseDoubleClick(object? sender, TappedEventArgs e) {
			if (!UIUtilities.IsLeftDoubleClick<TableViewRow>(listView, e))
				return;

			var vm = DataContext as ViewModelBase;
			if (vm is null || vm.HasError)
				return;
			okButton_Click(this, e);
		}

		static void SetFocus(SelectingItemsControl selector, object obj, DispatcherPriority prio) => Dispatcher.UIThread.Post(() => {
			if (selector.SelectedItem == obj) {
				if (selector.ContainerFromItem(obj) is IInputElement item)
					item.Focus();
			}
		}, prio);
	}
}
