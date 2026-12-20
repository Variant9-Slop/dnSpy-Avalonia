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
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Threading;
using dnSpy.AsmEditor.ViewHelpers;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.MVVM;
using WindowBase = dnSpy.Contracts.Controls.WindowBase;

namespace dnSpy.AsmEditor.DnlibDialogs {
	sealed partial class MemberPickerDlg : WindowBase {
		IDisposable? listBoxErrorBorderBrush;

		public MemberPickerDlg(IDocumentTreeView globalDocumentTreeView, IDocumentTreeView newDocumentTreeView) {
			InitializeComponent();
			DataContextChanged += (s, e) => {
				if (DataContext is MemberPickerVM data) {
					data.OpenAssembly = new OpenAssembly(globalDocumentTreeView.DocumentService);
					data.PropertyChanged += MemberPickerVM_PropertyChanged;
				}
			};

			var treeView = newDocumentTreeView.TreeView.UIObject;
			cpTreeView.Content = treeView;
			DragDrop.SetAllowDrop(treeView, false);
			treeView.BorderThickness = new Thickness(1);

			// Validated, but the tree view shows no error look
			var binding = CompiledBinding.Create<MemberPickerVM, object?>(a => a.SelectedItem, mode: BindingMode.TwoWay);
			treeView.Bind(SelectingItemsControl.SelectedItemProperty, binding);

			var cmd = new RelayCommand(a => {
				searchTextBox.SelectAll();
				searchTextBox.Focus();
			});
			ControlCommands.AddKey(this, cmd, KeyModifiers.Control, Key.E);
			ControlCommands.AddKey(this, cmd, KeyModifiers.Control, Key.F);
		}

		protected override void OnOpened(EventArgs e) {
			base.OnOpened(e);
			// After the tree view's queued focus of the selected node
			Dispatcher.UIThread.Post(() => searchTextBox.Focus(), DispatcherPriority.Loaded);
		}

		void MemberPickerVM_PropertyChanged(object? sender, PropertyChangedEventArgs e) {
			var vm = (MemberPickerVM)sender!;
			if (e.PropertyName == nameof(MemberPickerVM.TooManyResults)) {
				if (vm.TooManyResults)
					listBoxErrorBorderBrush ??= listBox.Bind(BorderBrushProperty, listBox.GetResourceObservable("CommonControlsTextBoxBorderError"));
				else {
					listBoxErrorBorderBrush?.Dispose();
					listBoxErrorBorderBrush = null;
				}
			}
		}
	}
}
