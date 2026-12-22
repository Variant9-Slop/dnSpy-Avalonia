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
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Menus {
	sealed class ContextMenuProvider : IContextMenuProvider {
		readonly MenuService menuService;
		readonly Control element;
		readonly Guid guid;
		readonly IGuidObjectsProvider? provider;
		readonly IContextMenuInitializer? initCtxMenu;
		readonly Guid ctxMenuGuid;

		public ContextMenuProvider(MenuService menuService, Control elem, Guid guid, IGuidObjectsProvider? provider, IContextMenuInitializer? initCtxMenu, Guid? ctxMenuGuid) {
			this.menuService = menuService;
			element = elem;
			this.guid = guid;
			this.provider = provider;
			this.initCtxMenu = initCtxMenu;
			this.ctxMenuGuid = ctxMenuGuid ?? new Guid(MenuConstants.CTX_MENU_GUID);
			// Added before the context menu so it runs before the context menu's own handler, which opens the
			// context menu that this handler sets
			elem.ContextRequested += FrameworkElement_ContextMenuOpening;
			elem.ContextMenu = new ContextMenu();
		}

		bool IsIgnored(object? sender, ContextRequestedEventArgs e) {
			if (!(element is ListBox))
				return false;

			var o = e.Source as Visual;
			while (o is not null) {
				if (o == element)
					return false;

				if (o is ScrollBar)
					return true;	// Don't set e.Handled

				o = UIUtilities.GetParent(o);
			}

			e.Handled = true;
			return true;
		}

		void FrameworkElement_ContextMenuOpening(object? sender, ContextRequestedEventArgs e) {
			if (IsIgnored(sender, e))
				return;

			bool openedFromKeyboard = !e.TryGetPosition(null, out _);
			bool? b = menuService.ShowContextMenu(e, element, ctxMenuGuid, ctxMenuGuid, new GuidObject(guid, element), provider, initCtxMenu, openedFromKeyboard);
			if (b is null)
				return;
			if (!b.Value)
				e.Handled = true;
			else if (openedFromKeyboard && element.ContextMenu is ContextMenu contextMenu) {
				// The context menu's own handler opens keyboard requests below the source element; open it here so a
				// placement set by the initializer (eg. at the text editor's caret) applies
				if (!contextMenu.IsSet(ContextMenu.PlacementProperty)) {
					contextMenu.Placement = PlacementMode.BottomEdgeAlignedLeft;
					contextMenu.PlacementTarget = e.Source as Control ?? element;
				}
				contextMenu.Open(element);
				e.Handled = true;
			}
		}

		public void Show(Control elem) {
			bool? b = menuService.ShowContextMenu(0, elem, ctxMenuGuid, ctxMenuGuid, new GuidObject(guid, element), provider, initCtxMenu, false);
			if (b == true && elem.ContextMenu is ContextMenu contextMenu) {
				contextMenu.Placement = PlacementMode.BottomEdgeAlignedLeft;
				contextMenu.PlacementTarget = elem;
				contextMenu.Open(elem);
			}
		}
	}
}
