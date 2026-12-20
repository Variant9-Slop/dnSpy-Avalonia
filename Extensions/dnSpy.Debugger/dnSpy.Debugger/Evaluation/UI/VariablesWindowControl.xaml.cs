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
using System.ComponentModel.Composition;
using System.Diagnostics;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using dnSpy.Contracts.Extension;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.TreeView;
using dnSpy.Debugger.Evaluation.ViewModel;
using ICSharpCode.TreeView;

namespace dnSpy.Debugger.Evaluation.UI {
	sealed partial class VariablesWindowControl : UserControl {
		static /*readonly*/ Lazy<VariablesWindowOperations>? variablesWindowOperations;

		[ExportAutoLoaded]
		sealed class Loader : IAutoLoaded {
			[ImportingConstructor]
			Loader(Lazy<VariablesWindowOperations> variablesWindowOperations) => VariablesWindowControl.variablesWindowOperations = variablesWindowOperations;
		}

		public SharpGridView? ListView => treeViewContentPresenter.Content as SharpGridView;
		public VariablesWindowControl() => InitializeComponent();
		public void SetTreeView(ITreeView treeView) {
			var listView = (SharpGridView?)treeView?.UIObject;
			if (treeViewContentPresenter.Content == listView)
				return;
			if (treeViewContentPresenter.Content is InputElement oldElem)
				oldElem.RemoveHandler(TextInputEvent, TreeView_PreviewTextInput);
			if (listView is not null)
				listView.AddHandler(TextInputEvent, TreeView_PreviewTextInput, RoutingStrategies.Tunnel);
			treeViewContentPresenter.Content = listView;
			((VariablesWindowNodeConverter)this.FindResource("variablesWindowNodeConverter")!).TreeView = treeView;
			if (listView is not null) {
				var columns = (AvaloniaList<TableViewColumn>)this.FindResource("GridView")!;
				listView.Columns = columns;
			}
		}

		void TreeView_PreviewTextInput(object? sender, TextInputEventArgs e) {
			Debug2.Assert(variablesWindowOperations is not null);
			if (variablesWindowOperations is null)
				return;
			if (!(treeViewContentPresenter.Content is SharpGridView listView) || listView.SelectedItems!.Count != 1)
				return;
			if (!(listView.DataContext is IVariablesWindowVM vm))
				return;
			if (!(e.Source is TableViewRow))
				return;
			var text = e.Text;
			if (text is null || text.Length == 0 || (text.Length == 1 && (text[0] == '\u001B' || text[0] == '\b')))
				return;
			if (variablesWindowOperations.Value.CanEdit(vm.VM)) {
				e.Handled = true;
				variablesWindowOperations.Value.Edit(vm.VM, text);
			}
		}
	}
}
