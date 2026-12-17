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
using Avalonia.Input;
using Avalonia.Interactivity;
using dnSpy.Contracts.Controls;

namespace dnSpy.Hex.Commands {
	sealed partial class SelectDlg : WindowBase {
		public SelectDlg() {
			InitializeComponent();
			DataContextChanged += (s, e) => {
				if (DataContext is SelectVM vm) {
					ControlCommands.AddKey(this, vm.SelectPositionAbsoluteCommand, KeyModifiers.Control, Key.D1);
					ControlCommands.AddKey(this, vm.SelectPositionFileCommand, KeyModifiers.Control, Key.D2);
					ControlCommands.AddKey(this, vm.SelectPositionRVACommand, KeyModifiers.Control, Key.D3);
					ControlCommands.AddKey(this, vm.SelectPositionCurrentCommand, KeyModifiers.Control, Key.D4);

					ControlCommands.AddKey(this, vm.SelectPositionCommand, KeyModifiers.Control, Key.O);
					ControlCommands.AddKey(this, vm.SelectLengthCommand, KeyModifiers.Control, Key.L);
				}
			};
			Loaded += OnLoaded;
		}

		protected override void OnOpened(EventArgs e) {
			base.OnOpened(e);
			startTextBox.Focus();
		}

		void OnLoaded(object? sender, RoutedEventArgs e) {
			Loaded -= OnLoaded;
			startTextBox.SelectAll();
			endTextBox.SelectAll();
		}
	}
}
