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
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Documents.Tabs.Dialogs {
	sealed partial class OpenDocumentListDlg : Contracts.Controls.WindowBase {
		public OpenDocumentListDlg() {
			InitializeComponent();
			listView.SelectionChanged += ListView_SelectionChanged;
			listView.KeyDown += ListView_KeyDown;
			var cmd = new RelayCommand(a => {
				searchBox.Focus();
				searchBox.SelectAll();
			});
			ControlCommands.AddKey(this, cmd, KeyModifiers.Control, Key.E);
			ControlCommands.AddKey(this, cmd, KeyModifiers.Control, Key.F);
		}

		protected override void OnOpened(EventArgs e) {
			base.OnOpened(e);
			searchBox.Focus();
		}

		void ListView_KeyDown(object? sender, KeyEventArgs e) {
			if (e.Key == Key.Delete && e.KeyModifiers == KeyModifiers.None) {
				if (DataContext is OpenDocumentListVM vm && vm.CanRemove)
					vm.Remove();
				e.Handled = true;
				return;
			}
		}

		void ListView_SelectionChanged(object? sender, SelectionChangedEventArgs e) {
			if (DataContext is OpenDocumentListVM vm)
				vm.SelectedItems = listView.SelectedItems!.OfType<DocumentListVM>().ToArray();
		}

		public IEnumerable<DocumentListVM> SelectedItems {
			get {
				foreach (DocumentListVM? vm in listView.SelectedItems!)
					yield return vm!;
			}
		}

		protected override void OnClosed(EventArgs e) {
			progressBar.IsIndeterminate = false;
			base.OnClosed(e);
			if (DataContext is IDisposable id)
				id.Dispose();
		}

		void ListView_MouseDoubleClick(object? sender, TappedEventArgs e) {
			if (!UIUtilities.IsLeftDoubleClick<TableViewRow>(listView, e))
				return;
			ClickOK();
		}
	}
}
