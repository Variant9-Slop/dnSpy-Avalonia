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
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Output {
	interface IOutputContent : IUIObjectProvider {
		void OnShow();
		void OnClose();
		void OnVisible();
		void OnHidden();
		double ZoomLevel { get; }
	}

	[Export(typeof(IOutputContent))]
	sealed class OutputContent : IOutputContent {
		public object? UIObject => OutputControl;
		public IInputElement? FocusedElement => OutputService.FocusedElement;
		public Control? ZoomElement => OutputControl;
		public double ZoomLevel => OutputService.ZoomLevel;
		IOutputServiceInternal OutputService => vmOutput.Value;

		OutputControl OutputControl {
			get {
				if (outputControl.DataContext is null)
					outputControl.DataContext = OutputService;
				return outputControl;
			}
		}
		readonly OutputControl outputControl;

		readonly Lazy<IOutputServiceInternal> vmOutput;
		readonly OutputCommands outputCommands;

		[ImportingConstructor]
		OutputContent(IWpfCommandService wpfCommandService, Lazy<IOutputServiceInternal> outputVM, OutputCommands outputCommands) {
			outputControl = new OutputControl();
			vmOutput = outputVM;
			this.outputCommands = outputCommands;

			wpfCommandService.Add(ControlConstants.GUID_OUTPUT_CONTROL, outputControl);
			var cmds = wpfCommandService.GetCommands(ControlConstants.GUID_OUTPUT_CONTROL);
			cmds.Add(FocusCommandId.Save, new RelayCommand(
				a => OutputService.SaveText(),
				a => OutputService.CanSaveText));
			cmds.Add(outputCommands.CopyCommand, KeyModifiers.Control, Key.C);
			cmds.Add(outputCommands.CopyCommand, KeyModifiers.Control, Key.Insert);
			cmds.Add(outputCommands.ClearAllCommand, KeyModifiers.Control, Key.L);
			for (int i = 0; i < 10; i++) {
				int tmpIndex = i;
				int num = i + 1;
				cmds.Add(new RelayCommand(
					a => SelectLog(tmpIndex),
					a => OutputService.CanSelectLog(tmpIndex)), KeyModifiers.Control, Key.D0 + num % 10);
			}

			outputControl.AddHandler(InputElement.KeyDownEvent, OutputControl_PreviewKeyDown, RoutingStrategies.Tunnel);
		}

		void OutputControl_PreviewKeyDown(object? sender, KeyEventArgs e) {
			if (!waitingForSecondKey && e.KeyModifiers == KeyModifiers.Control && e.Key == Key.E) {
				waitingForSecondKey = true;
				e.Handled = true;
				return;
			}
			if (waitingForSecondKey && (e.KeyModifiers == KeyModifiers.Control || e.KeyModifiers == KeyModifiers.None) && e.Key == Key.W) {
				waitingForSecondKey = false;
				e.Handled = true;
				outputCommands.ToggleWordWrapCommand.Execute(null);
				return;
			}

			waitingForSecondKey = false;
		}
		bool waitingForSecondKey;

		void SelectLog(int tmpIndex) {
			var vm = OutputService.SelectLog(tmpIndex);
			Debug2.Assert(vm is not null);
			if (vm is null)
				return;
			vm.FocusedElement?.Focus();
			// Must use Loaded prio or the normal text editor could get focus
			Dispatcher.UIThread.Post(() => {
				if (OutputService.SelectedOutputBufferVM == vm)
					vm.FocusedElement?.Focus();
			}, DispatcherPriority.Loaded);
		}

		public void OnShow() { }
		public void OnClose() { }
		public void OnHidden() { }
		public void OnVisible() { }
	}
}
