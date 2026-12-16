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

using System.Windows.Input;
using dnSpy.Contracts.Controls;

namespace dnSpy.Contracts.Command {
	/// <summary>
	/// Implemented by menu items and toolbar buttons that execute an <see cref="ICommand"/> or a <see cref="Controls.FocusCommandId"/>.
	/// Exactly one of <see cref="Command"/> and <see cref="FocusCommandId"/> is not null.
	/// </summary>
	public interface ICommandHolder {
		/// <summary>
		/// Returns the original <see cref="ICommand"/> instance, or null if <see cref="FocusCommandId"/> is used
		/// </summary>
		ICommand? Command { get; }

		/// <summary>
		/// Returns the focus command, or null if <see cref="Command"/> is used. It's executed with
		/// <see cref="IWpfCommandService.Execute(Controls.FocusCommandId, Avalonia.Controls.Control?)"/>
		/// </summary>
		FocusCommandId? FocusCommand { get; }
	}
}
