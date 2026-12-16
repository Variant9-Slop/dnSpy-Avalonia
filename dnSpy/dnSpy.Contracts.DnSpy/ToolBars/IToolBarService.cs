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

namespace dnSpy.Contracts.ToolBars {
	/// <summary>
	/// ToolBar manager
	/// </summary>
	interface IToolBarService {
		/// <summary>
		/// Creates a toolbar: fills an <see cref="ItemsControl"/> with the toolbar items
		/// </summary>
		/// <param name="toolBar">The toolbar to initialize (its items are replaced), or null to create a new instance of the
		/// shell's toolbar control, which derives from <see cref="ItemsControl"/>, and initialize it</param>
		/// <param name="toolBarGuid">Guid of toolbar, eg. <see cref="ToolBarConstants.APP_TB_GUID"/></param>
		/// <param name="commandTarget">Command target for toolbar items, eg. the owner window, or null</param>
		/// <returns><paramref name="toolBar"/>, or the created toolbar if it was null</returns>
		ItemsControl InitializeToolBar(ItemsControl? toolBar, Guid toolBarGuid, Control? commandTarget);
	}
}
