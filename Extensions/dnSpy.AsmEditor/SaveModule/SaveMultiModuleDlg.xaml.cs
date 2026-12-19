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

using Avalonia.Controls;
using Avalonia.Input;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Utilities;

namespace dnSpy.AsmEditor.SaveModule {
	sealed partial class SaveMultiModuleDlg : SaveModuleWindow {
		public SaveMultiModuleDlg() {
			InitializeComponent();
			optionsButton.Command = new RelayCommand(Options_Executed, Options_CanExecute);
		}

		bool Options_CanExecute(object? parameter) =>
			parameter is SaveOptionsVM;
		void Options_Executed(object? parameter) =>
			ShowOptions((SaveOptionsVM)parameter!);

		void listBox_MouseDoubleClick(object? sender, TappedEventArgs e) {
			if (!UIUtilities.IsLeftDoubleClick<ListBoxItem>(listBox, e))
				return;
			ShowOptions((SaveOptionsVM)listBox.SelectedItem!);
		}
	}
}
