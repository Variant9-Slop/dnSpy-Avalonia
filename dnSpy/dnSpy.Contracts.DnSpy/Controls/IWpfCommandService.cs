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
using Avalonia.Controls;

namespace dnSpy.Contracts.Controls {
	/// <summary>
	/// Command service: key bindings and focus command handlers shared by all controls of a kind
	/// (<see cref="IWpfCommands"/>), and execution of focus commands. The registrations are stored on each control
	/// with <see cref="ControlCommands"/>, which also holds the registrations of single controls.
	/// </summary>
	public interface IWpfCommandService {
		/// <summary>
		/// Adds an element. The element is stored in a <see cref="WeakReference"/>. The key bindings and focus command
		/// handlers of <see cref="GetCommands(Guid)"/>, existing and added later, are added to it with <see cref="ControlCommands"/>.
		/// </summary>
		/// <param name="guid">Guid, eg. <see cref="ControlConstants.GUID_MAINWINDOW"/></param>
		/// <param name="elem">Element</param>
		void Add(Guid guid, Control elem);

		/// <summary>
		/// Removes an element. Registrations added later aren't added to it; the ones it has stay.
		/// </summary>
		/// <param name="guid">Guid, eg. <see cref="ControlConstants.GUID_MAINWINDOW"/></param>
		/// <param name="elem">Element</param>
		void Remove(Guid guid, Control elem);

		/// <summary>
		/// Gets a <see cref="IWpfCommands"/> instance
		/// </summary>
		/// <param name="guid">Guid, eg. <see cref="ControlConstants.GUID_MAINWINDOW"/></param>
		/// <returns>The registrations of the controls added with <paramref name="guid"/></returns>
		IWpfCommands GetCommands(Guid guid);

		/// <summary>
		/// Checks whether a focus command can execute, see <see cref="ControlCommands.CanExecute(FocusCommandId, Avalonia.Visual)"/>
		/// </summary>
		/// <param name="command">Focus command</param>
		/// <param name="target">Element to start at, or null to start at the element that had keyboard focus before a
		/// menu was opened, or else at the focused element of the active window</param>
		/// <returns><see langword="true"/> if a handler or a text box can execute the command</returns>
		bool CanExecute(FocusCommandId command, Control? target = null);

		/// <summary>
		/// Executes a focus command, see <see cref="ControlCommands.Execute(FocusCommandId, Avalonia.Visual)"/>. Used by
		/// menu items and toolbar buttons that hold a focus command (<see cref="Command.ICommandHolder.FocusCommand"/>).
		/// </summary>
		/// <param name="command">Focus command</param>
		/// <param name="target">Element to start at, or null to start at the element that had keyboard focus before a
		/// menu was opened, or else at the focused element of the active window</param>
		void Execute(FocusCommandId command, Control? target = null);
	}
}
