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

using System.Collections;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;

namespace dnSpy.Contracts.Controls.ToolWindows {
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
	public sealed class ListBoxSelectedItemsAP {
		public static readonly AttachedProperty<IList> SelectedItemsVMProperty = AvaloniaProperty.RegisterAttached<ListBoxSelectedItemsAP, ListBox, IList>(
			"SelectedItemsVM");

		public static void SetSelectedItemsVM(ListBox listBox, IList value) =>
			listBox.SetValue(SelectedItemsVMProperty, value);
		public static IList GetSelectedItemsVM(ListBox listBox) =>
			listBox.GetValue(SelectedItemsVMProperty);

		static ListBoxSelectedItemsAP() => SelectedItemsVMProperty.Changed.AddClassHandler<ListBox>(SelectedItemsVMPropertyChangedCallback);

		static void SelectedItemsVMPropertyChangedCallback(ListBox lb, AvaloniaPropertyChangedEventArgs e) {
			var vmColl = e.NewValue as IList;
			if (vmColl is null)
				return;
			var ncc = vmColl as INotifyCollectionChanged;
			if (ncc is null)
				return;

			vmColl.Clear();
			if (lb.SelectedItems is IList selectedItems) {
				foreach (var item in selectedItems)
					vmColl.Add(item);
			}
			// The list box uses the view model's list as its selection: it updates the list when the selection
			// changes (also when its items are reset) and selects the items added to the list
			lb.SelectedItems = vmColl;
		}
	}
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
}
