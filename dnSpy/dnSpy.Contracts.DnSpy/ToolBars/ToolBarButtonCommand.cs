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

using System.Diagnostics;
using System.Windows.Input;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Controls;

namespace dnSpy.Contracts.ToolBars {
	/// <summary>
	/// Toolbar button base class
	/// </summary>
	public abstract class ToolBarButtonCommand : ToolBarButtonBase, ICommandHolder {
		/// <summary>
		/// Gets the real command or null if <see cref="FocusCommandId"/> is used
		/// </summary>
		public ICommand? Command { get; }

		/// <summary>
		/// Gets the focus command or null if <see cref="Command"/> is used
		/// </summary>
		public FocusCommandId? FocusCommand { get; }

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="realCommand">Real command that gets executed the button is pressed</param>
		protected ToolBarButtonCommand(ICommand realCommand) => Command = realCommand;

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="focusCommand">Focus command that gets executed when the button is pressed</param>
		protected ToolBarButtonCommand(FocusCommandId focusCommand) => FocusCommand = focusCommand;

		/// <inheritdoc/>
		public override void Execute(IToolBarItemContext context) {
			Debug.Assert(Command is not null, "A focus command is executed by IWpfCommandService");
			Command?.Execute(context);
		}

		/// <summary>
		/// Returns whether <see cref="Command"/> can execute, or <see langword="true"/> if <see cref="FocusCommand"/> is
		/// used: the toolbar checks a focus command with <see cref="IWpfCommandService.CanExecute(FocusCommandId, Avalonia.Controls.Control?)"/>
		/// </summary>
		/// <param name="context">Context</param>
		/// <returns><see langword="true"/> if the button is enabled</returns>
		public override bool IsEnabled(IToolBarItemContext context) => Command?.CanExecute(context) ?? true;
	}
}
