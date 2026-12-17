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
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace dnSpy.Language.Intellisense {
	// The list boxes scroll by pixel; item counts and positions are converted with the height of a realized item
	static class WpfUtils {
		public static void ScrollSelectedItemIntoView(ListBox lb, bool center) {
			var item = lb.SelectedItem;
			if (item is null)
				return;
			lb.ScrollIntoView(item);
			var lbItem = lb.ContainerFromItem(item) as ListBoxItem;
			if (lbItem is null)
				return;
			lbItem.Focus();

			if (!center)
				return;
			var scrollViewer = TryGetScrollViewer(lb);
			if (scrollViewer is not null && GetItemHeight(lb) is double itemHeight) {
				int index = lb.Items.IndexOf(item);
				int itemsPerPage = (int)Math.Max(1, Math.Floor(scrollViewer.Viewport.Height / itemHeight));
				scrollViewer.Offset = scrollViewer.Offset.WithY(Math.Max(0, index - itemsPerPage / 2) * itemHeight);
			}
		}

		static T? FindVisualChild<T>(Visual obj) where T : Visual {
			foreach (var child in obj.GetVisualChildren()) {
				if (child is T res)
					return res;

				var res2 = FindVisualChild<T>(child);
				if (res2 is not null)
					return res2;
			}

			return null;
		}

		public static ScrollViewer? TryGetScrollViewer(ListBox lb)=> FindVisualChild<ScrollViewer>(lb);

		static double? GetItemHeight(ListBox lb) {
			var height = lb.GetRealizedContainers().FirstOrDefault()?.Bounds.Height ?? 0;
			return height > 0 ? height : null;
		}

		public static int GetItemsPerPage(ListBox lb, int defaultValue) {
			var scrollViewer = TryGetScrollViewer(lb);
			if (scrollViewer is null || GetItemHeight(lb) is not double itemHeight)
				return defaultValue;
			return (int)Math.Max(1, Math.Floor(scrollViewer.Viewport.Height / itemHeight));
		}

		public static void Scroll(ListBox lb, int lines) {
			var scrollViewer = TryGetScrollViewer(lb);
			if (scrollViewer is null || GetItemHeight(lb) is not double itemHeight)
				return;
			// Positive values scroll up
			scrollViewer.Offset = scrollViewer.Offset.WithY(Math.Max(0, scrollViewer.Offset.Y - lines * itemHeight));
		}

		public static void ScrollToTop(ListBox lb) {
			var scrollViewer = TryGetScrollViewer(lb);
			if (scrollViewer is null)
				return;
			scrollViewer.ScrollToHome();
			if (lb.Items.Count != 0)
				lb.SelectedItem = lb.Items[0];
		}

		public static void ScrollToBottom(ListBox lb) {
			var scrollViewer = TryGetScrollViewer(lb);
			if (scrollViewer is null)
				return;
			scrollViewer.ScrollToEnd();
			if (lb.Items.Count != 0)
				lb.SelectedItem = lb.Items[lb.Items.Count - 1];
		}
	}
}
