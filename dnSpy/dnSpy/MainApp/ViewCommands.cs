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
using System.Windows.Input;
using Avalonia.Input;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Extension;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.MVVM;

namespace dnSpy.MainApp {
	[Export, ExportAutoLoaded]
	sealed class FullScreenInit : IAutoLoaded {
		public ICommand FullScreenCommand { get; }

		[ImportingConstructor]
		FullScreenInit(IAppWindow appWindow, IDocumentTreeView documentTreeView) {
			var window = (MetroWindow)appWindow.MainWindow;
			FullScreenCommand = new RelayCommand(a => window.IsFullScreen = !window.IsFullScreen);
			appWindow.MainWindowCommands.Add(FullScreenCommand, KeyModifiers.Shift | KeyModifiers.Alt, Key.Enter);
			appWindow.MainWindowCommands.Add(new RelayCommand(a => documentTreeView.TreeView.CollapseUnusedNodes()), KeyModifiers.Control | KeyModifiers.Shift, Key.P);
		}
	}

	[ExportMenuItem(OwnerGuid = MenuConstants.APP_MENU_VIEW_GUID, Header = "res:FullScreenCommand", InputGestureText = "res:FullScreenKey", Icon = DsImagesAttribute.AutoSizeOptimize, Group = MenuConstants.GROUP_APP_MENU_VIEW_OPTS, Order = 20)]
	sealed class FullScreenCommand : MenuItemCommand {
		readonly MetroWindow window;

		[ImportingConstructor]
		public FullScreenCommand(IAppWindow appWindow, FullScreenInit fullScreenInit)
			: base(fullScreenInit.FullScreenCommand) => window = (MetroWindow)appWindow.MainWindow;

		public override bool IsChecked(IMenuItemContext context) => window.IsFullScreen;
	}

	[ExportMenuItem(OwnerGuid = MenuConstants.APP_MENU_FILE_GUID, Header = "res:ExitAppCommand", Icon = DsImagesAttribute.CloseSolution, InputGestureText = "res:ExitAppKey", Group = MenuConstants.GROUP_APP_MENU_FILE_EXIT, Order = 1000000)]
	sealed class MenuFileExitCommand : MenuItemCommand {
		public MenuFileExitCommand()
			: base(FocusCommandId.Close) {
		}
	}

	[ExportMenuItem(OwnerGuid = MenuConstants.APP_MENU_VIEW_GUID, Header = "res:CollapseTreeViewNodesCommand", InputGestureText = "res:ShortCutKeyCtrlShiftP", Icon = DsImagesAttribute.OneLevelUp, Group = MenuConstants.GROUP_APP_MENU_VIEW_OPTS, Order = 30)]
	sealed class CollapseTreeViewCommand : MenuItemBase {
		readonly IDocumentTreeView documentTreeView;

		[ImportingConstructor]
		CollapseTreeViewCommand(IDocumentTreeView documentTreeView) => this.documentTreeView = documentTreeView;

		public override void Execute(IMenuItemContext context) => documentTreeView.TreeView.CollapseUnusedNodes();
	}
}
