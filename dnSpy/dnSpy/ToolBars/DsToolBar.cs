/*
    Copyright (C) 2026 Variant9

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

using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace dnSpy.ToolBars {
	/// <summary>
	/// The toolbar. Its items are shown in one row (<see cref="DsToolBarPanel"/>); the items from the first one that
	/// doesn't fit are hidden. Buttons, toggle buttons, check boxes, radio buttons, combo boxes, text boxes, menus and
	/// separators that are items of the toolbar get the <see cref="ToolBarClass"/> style class, which gives them the
	/// toolbar look.
	/// </summary>
	sealed class DsToolBar : ItemsControl {
		/// <summary>
		/// Style class of the toolbar's buttons, toggle buttons, check boxes, radio buttons, combo boxes, text boxes,
		/// menus and separators
		/// </summary>
		public const string ToolBarClass = "ToolBar";

		static readonly FuncTemplate<Panel?> DefaultPanel = new FuncTemplate<Panel?>(() => new DsToolBarPanel());

		static DsToolBar() {
			ItemsPanelProperty.OverrideDefaultValue<DsToolBar>(DefaultPanel);
			KeyboardNavigation.TabNavigationProperty.OverrideDefaultValue<DsToolBar>(KeyboardNavigationMode.Cycle);
		}

		protected override void PrepareContainerForItemOverride(Control container, object? item, int index) {
			base.PrepareContainerForItemOverride(container, item, index);

			var type = container.GetType();
			if (type == typeof(Button) || type == typeof(ToggleButton) || type == typeof(Separator) ||
				type == typeof(CheckBox) || type == typeof(RadioButton) || type == typeof(ComboBox) ||
				type == typeof(TextBox) || type == typeof(Menu))
				container.Classes.Add(ToolBarClass);
		}

		protected override void OnKeyDown(KeyEventArgs e) {
			if (e.Source is Control current && ItemsControlFromItemContainer(current) == this && current.GetVisualParent() is Panel itemsHost) {
				Control? newFocusElement = null;
				switch (e.Key) {
				case Key.Home:
					newFocusElement = itemsHost.Children[0];
					break;
				case Key.End:
					newFocusElement = itemsHost.Children[itemsHost.Children.Count - 1];
					break;
				case Key.Escape:
					TopLevel.GetTopLevel(this)?.FocusManager?.Focus(null);
					break;
				}

				if (newFocusElement is not null && newFocusElement.Focus())
					e.Handled = true;
			}

			if (!e.Handled)
				base.OnKeyDown(e);
		}
	}
}
