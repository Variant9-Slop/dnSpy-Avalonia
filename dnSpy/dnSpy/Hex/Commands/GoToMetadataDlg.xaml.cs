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
	sealed partial class GoToMetadataDlg : WindowBase {
		public GoToMetadataDlg() {
			InitializeComponent();
			DataContextChanged += (s, e) => {
				if (DataContext is GoToMetadataVM vm) {
					ControlCommands.AddKey(this, vm.GoToMetadataTableCommand, KeyModifiers.Control, Key.D1);
					ControlCommands.AddKey(this, vm.GoToMetadataMemberRvaCommand, KeyModifiers.Control, Key.D2);
					ControlCommands.AddKey(this, vm.GoToMetadataBlobCommand, KeyModifiers.Control, Key.D3);
					ControlCommands.AddKey(this, vm.GoToMetadatatStringsCommand, KeyModifiers.Control, Key.D4);
					ControlCommands.AddKey(this, vm.GoToMetadataUSCommand, KeyModifiers.Control, Key.D5);
					ControlCommands.AddKey(this, vm.GoToMetadataGUIDCommand, KeyModifiers.Control, Key.D6);
				}
			};
			Loaded += OnLoaded;
		}

		protected override void OnOpened(EventArgs e) {
			base.OnOpened(e);
			numberTextBox.Focus();
		}

		void OnLoaded(object? sender, RoutedEventArgs e) {
			Loaded -= OnLoaded;
			numberTextBox.SelectAll();
		}
	}
}
