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
using Avalonia.Input;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Extension;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Debugger.DbgUI {
	[ExportAutoLoaded]
	sealed class KeyboardShortcutCommands : IAutoLoaded {
		[ImportingConstructor]
		KeyboardShortcutCommands(IWpfCommandService wpfCommandService, Lazy<Debugger> debugger) {
			var cmds = wpfCommandService.GetCommands(ControlConstants.GUID_MAINWINDOW);
			cmds.Add(new RelayCommand(a => debugger.Value.DeleteAllBreakpointsAskUser(), a => debugger.Value.CanDeleteAllBreakpoints), KeyModifiers.Control | KeyModifiers.Shift, Key.F9);
			cmds.Add(new RelayCommand(a => debugger.Value.ToggleCreateBreakpoint(), a => debugger.Value.CanToggleCreateBreakpoint), KeyModifiers.None, Key.F9);
			cmds.Add(new RelayCommand(a => debugger.Value.ToggleEnableBreakpoint(), a => debugger.Value.CanToggleEnableBreakpoint), KeyModifiers.Control, Key.F9);

			cmds.Add(new RelayCommand(a => debugger.Value.StartWithoutDebugging(), a => debugger.Value.CanStartWithoutDebugging), KeyModifiers.Control, Key.F5);
			cmds.Add(new RelayCommand(a => debugger.Value.AttachProgram(), a => debugger.Value.CanAttachProgram), KeyModifiers.Control | KeyModifiers.Alt, Key.P);
			cmds.Add(new RelayCommand(a => debugger.Value.BreakAll(), a => debugger.Value.CanBreakAll), KeyModifiers.Control | KeyModifiers.Alt, Key.Cancel);
			cmds.Add(new RelayCommand(a => debugger.Value.Restart(), a => debugger.Value.CanRestart), KeyModifiers.Control | KeyModifiers.Shift, Key.F5);
			cmds.Add(new RelayCommand(a => debugger.Value.StopDebugging(), a => debugger.Value.CanStopDebugging), KeyModifiers.Shift, Key.F5);
			cmds.Add(new RelayCommand(a => debugger.Value.ContinueOrDebugProgram(), a => debugger.Value.CanContinueOrDebugProgram), KeyModifiers.None, Key.F5);
			cmds.Add(new RelayCommand(a => debugger.Value.StepIntoOrDebugProgram(), a => debugger.Value.CanStepIntoOrDebugProgram), KeyModifiers.None, Key.F11);
			cmds.Add(new RelayCommand(a => debugger.Value.StepOverOrDebugProgram(), a => debugger.Value.CanStepOverOrDebugProgram), KeyModifiers.None, Key.F10);
			cmds.Add(new RelayCommand(a => debugger.Value.StepOut(), a => debugger.Value.CanStepOut), KeyModifiers.Shift, Key.F11);
			cmds.Add(new RelayCommand(a => debugger.Value.ShowNextStatement(), a => debugger.Value.CanShowNextStatement), KeyModifiers.Alt, Key.Multiply);
			cmds.Add(new RelayCommand(a => debugger.Value.SetNextStatement(), a => debugger.Value.CanSetNextStatement), KeyModifiers.Control | KeyModifiers.Shift, Key.F10);
			cmds.Add(new RelayCommand(a => debugger.Value.StepIntoCurrentProcess(), a => debugger.Value.CanStepIntoCurrentProcess), KeyModifiers.Control | KeyModifiers.Alt, Key.F11);
			cmds.Add(new RelayCommand(a => debugger.Value.StepOverCurrentProcess(), a => debugger.Value.CanStepOverCurrentProcess), KeyModifiers.Control | KeyModifiers.Alt, Key.F10);
			cmds.Add(new RelayCommand(a => debugger.Value.StepOutCurrentProcess(), a => debugger.Value.CanStepOutCurrentProcess), KeyModifiers.Control | KeyModifiers.Alt | KeyModifiers.Shift, Key.F11);
		}
	}
}
