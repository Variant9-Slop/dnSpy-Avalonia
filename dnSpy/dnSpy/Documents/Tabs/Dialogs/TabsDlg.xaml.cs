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

using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Documents.Tabs.Dialogs {
	partial class TabsDlg : Contracts.Controls.WindowBase {
		public TabsDlg() {
			InitializeComponent();
			listView.SelectionChanged += ListView_SelectionChanged;
			UIUtilities.FocusSelector(listView);
			ControlCommands.AddKey(this, new RelayCommand(a => ClickCancel()), KeyModifiers.None, Key.Escape);
		}

		void ListView_SelectionChanged(object? sender, SelectionChangedEventArgs e) {
			if (DataContext is TabsVM vm)
				vm.SelectedItems = listView.SelectedItems!.OfType<TabVM>().ToArray();
		}

		void ListView_MouseDoubleClick(object? sender, TappedEventArgs e) {
			if (!UIUtilities.IsLeftDoubleClick<TableViewRow>(listView, e))
				return;
			ExitDialog();
		}

		void activateButton_Click(object? sender, RoutedEventArgs e) => ExitDialog();

		void ExitDialog() {
			var vm = DataContext as TabsVM;
			if (vm is null)
				return;
			vm.Activate(listView.SelectedItem as TabVM);
			ClickOK();
		}
	}
}
