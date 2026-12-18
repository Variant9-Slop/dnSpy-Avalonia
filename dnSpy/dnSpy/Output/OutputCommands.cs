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
using System.Windows.Input;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Output {
	[Export]
	sealed class OutputCommands {
		public ICommand CopyCommand { get; }
		public ICommand ClearAllCommand { get; }
		public ICommand ToggleWordWrapCommand { get; }
		public ICommand ToggleShowLineNumbersCommand { get; }
		public ICommand ToggleShowTimestampsCommand { get; }

		[ImportingConstructor]
		OutputCommands(Lazy<IOutputServiceInternal> outputService) {
			CopyCommand = new RelayCommand(a => outputService.Value.Copy(), a => outputService.Value.CanCopy);
			ClearAllCommand = new RelayCommand(a => outputService.Value.ClearAll(), a => outputService.Value.CanClearAll);
			ToggleWordWrapCommand = new RelayCommand(a => outputService.Value.WordWrap = !outputService.Value.WordWrap, a => true);
			ToggleShowLineNumbersCommand = new RelayCommand(a => outputService.Value.ShowLineNumbers = !outputService.Value.ShowLineNumbers, a => true);
			ToggleShowTimestampsCommand = new RelayCommand(a => outputService.Value.ShowTimestamps = !outputService.Value.ShowTimestamps, a => true);
		}
	}
}
