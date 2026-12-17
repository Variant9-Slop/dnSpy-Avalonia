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

using System.ComponentModel.Composition;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor {
	[Export(typeof(IAvaloniaTextViewCreationListener))]
	[ContentType(ContentTypes.Text)]
	[TextViewRole(PredefinedTextViewRoles.Interactive)]
	sealed class CopyWpfTextViewCreationListener : IAvaloniaTextViewCreationListener {
		public void TextViewCreated(IAvaloniaTextView textView) {
			var dsTextView = textView as IDsWpfTextView;
			if (dsTextView is null)
				return;
			ControlCommands.AddFocusHandler(textView.VisualElement, FocusCommandId.Cut, new RelayCommand(a => dsTextView.CommandTarget.Execute(CommandConstants.StandardGroup, (int)StandardIds.Cut), a => dsTextView.CommandTarget.CanExecute(CommandConstants.StandardGroup, (int)StandardIds.Cut) == CommandTargetStatus.Handled));
			ControlCommands.AddFocusHandler(textView.VisualElement, FocusCommandId.Copy, new RelayCommand(a => dsTextView.CommandTarget.Execute(CommandConstants.StandardGroup, (int)StandardIds.Copy), a => dsTextView.CommandTarget.CanExecute(CommandConstants.StandardGroup, (int)StandardIds.Copy) == CommandTargetStatus.Handled));
			ControlCommands.AddFocusHandler(textView.VisualElement, FocusCommandId.Paste, new RelayCommand(a => dsTextView.CommandTarget.Execute(CommandConstants.StandardGroup, (int)StandardIds.Paste), a => dsTextView.CommandTarget.CanExecute(CommandConstants.StandardGroup, (int)StandardIds.Paste) == CommandTargetStatus.Handled));
			ControlCommands.AddFocusHandler(textView.VisualElement, FocusCommandId.SelectAll, new RelayCommand(a => dsTextView.CommandTarget.Execute(CommandConstants.TextEditorGroup, (int)TextEditorIds.SELECTALL), a => dsTextView.CommandTarget.CanExecute(CommandConstants.TextEditorGroup, (int)TextEditorIds.SELECTALL) == CommandTargetStatus.Handled));
		}
	}
}
