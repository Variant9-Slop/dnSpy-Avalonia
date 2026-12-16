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
using System.Windows.Input;
using Avalonia.Input;

namespace dnSpy.Contracts.Controls {
	/// <summary>
	/// Stores commands and key bindings added to all controls of a kind, see <see cref="IWpfCommandService"/>
	/// </summary>
	public interface IWpfCommands {
		/// <summary>
		/// Gets the guid
		/// </summary>
		Guid Guid { get; }

		/// <summary>
		/// Adds a key binding to all controls of this kind, now and later added ones, with
		/// <see cref="ControlCommands.AddKey(Avalonia.Controls.Control, ICommand, KeyModifiers, Key)"/>. See
		/// <see cref="ControlCommands"/> for how keys are matched; the command is called with the control as the parameter.
		/// </summary>
		/// <param name="command">Gets called when the key combination is pressed</param>
		/// <param name="modifiers">Modifiers</param>
		/// <param name="key">Key, ignored if it's <see cref="Key.None"/></param>
		void Add(ICommand command, KeyModifiers modifiers, Key key);

		/// <summary>
		/// Adds a handler of a focus command to all controls of this kind, now and later added ones, with
		/// <see cref="ControlCommands.AddFocusHandler(Avalonia.Controls.Control, FocusCommandId, ICommand)"/>. A focus
		/// command can have several handlers; the first one that can execute runs. The handler is called with the
		/// control as the parameter.
		/// </summary>
		/// <param name="command">Focus command</param>
		/// <param name="realCommand">Handles <paramref name="command"/></param>
		void Add(FocusCommandId command, ICommand realCommand);
	}
}
