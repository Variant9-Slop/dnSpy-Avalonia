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

namespace dnSpy.AsmEditor.UndoRedo {
	[Export]
	sealed class UndoRoutedCommands {
		public ICommand Undo { get; }
		public ICommand Redo { get; }

		[ImportingConstructor]
		UndoRoutedCommands(Lazy<IUndoCommandService> undoCommandService) {
			// Our own Undo/Redo commands, so if a text box has the focus (eg. search pane), it
			// keeps its own undo/redo, and the undo/redo toolbar buttons are enabled/disabled based
			// on the asm editor's undo/redo state, not the text box's undo/redo state.
			Undo = new RelayCommand(a => undoCommandService.Value.Undo(), a => undoCommandService.Value.CanUndo);
			Redo = new RelayCommand(a => undoCommandService.Value.Redo(), a => undoCommandService.Value.CanRedo);
		}
	}
}
