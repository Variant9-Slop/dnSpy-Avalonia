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

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace dnSpy.Contracts.MVVM {
	/// <summary>
	/// A read-only, sorted and filtered view of an <see cref="ObservableCollection{T}"/> that follows the changes of
	/// the source collection. A list control can show it as its items source.
	/// </summary>
	/// <remarks>
	/// Changes are reported as single-item adds and removes, also when <see cref="Filter"/> changes, never as a reset,
	/// so a list control showing the collection raises no deselect and reselect events for the items that stay visible,
	/// and its focused row and selection anchor survive. Items that compare equal keep the order in which they became
	/// visible.
	/// </remarks>
	/// <typeparam name="T">Type of the items</typeparam>
	public class SortedFilteredCollection<T> : ReadOnlyObservableCollection<T> where T : class {
		readonly ObservableCollection<T> source;
		readonly ObservableCollection<T> visible;
		readonly HashSet<T> visibleSet;
		readonly IComparer comparer;

		/// <summary>
		/// Gets/sets the filter, or null to show all items. Setting it updates the visible items.
		/// </summary>
		public Predicate<T>? Filter {
			get => filter;
			set {
				filter = value;
				Refresh();
			}
		}
		Predicate<T>? filter;

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="source">Source collection</param>
		/// <param name="comparer">Sort order of the visible items</param>
		public SortedFilteredCollection(ObservableCollection<T> source, IComparer comparer)
			: this(source, comparer, new ObservableCollection<T>()) {
		}

		SortedFilteredCollection(ObservableCollection<T> source, IComparer comparer, ObservableCollection<T> visible)
			: base(visible) {
			this.source = source ?? throw new ArgumentNullException(nameof(source));
			this.comparer = comparer ?? throw new ArgumentNullException(nameof(comparer));
			this.visible = visible;
			visibleSet = new HashSet<T>(ReferenceEqualityComparer.Instance);
			Refresh();
			source.CollectionChanged += Source_CollectionChanged;
		}

		/// <summary>
		/// Checks the filter again: hides the visible items it no longer accepts and shows the hidden items it now accepts
		/// </summary>
		public void Refresh() {
			for (int i = visible.Count - 1; i >= 0; i--) {
				var item = visible[i];
				if (!IsAccepted(item)) {
					visibleSet.Remove(item);
					visible.RemoveAt(i);
				}
			}
			foreach (var item in source) {
				if (!visibleSet.Contains(item))
					TryAdd(item);
			}
		}

		bool IsAccepted(T item) => filter is null || filter(item);

		void TryAdd(T item) {
			if (!IsAccepted(item) || !visibleSet.Add(item))
				return;
			visible.Insert(GetInsertionIndex(item), item);
		}

		// Index after the last visible item that sorts before or equal to the item
		int GetInsertionIndex(T item) {
			int lo = 0, hi = visible.Count;
			while (lo < hi) {
				int mid = lo + (hi - lo) / 2;
				if (comparer.Compare(visible[mid], item) <= 0)
					lo = mid + 1;
				else
					hi = mid;
			}
			return lo;
		}

		void Remove(T item) {
			if (!visibleSet.Remove(item))
				return;
			// The item is among the items that compare equal to it, which end just before the insertion index. If its sort
			// key has changed since it was added, it can be anywhere.
			int end = GetInsertionIndex(item);
			for (int i = end - 1; i >= 0; i--) {
				if (visible[i] == item) {
					visible.RemoveAt(i);
					return;
				}
			}
			for (int i = end; i < visible.Count; i++) {
				if (visible[i] == item) {
					visible.RemoveAt(i);
					return;
				}
			}
		}

		void Source_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) {
			switch (e.Action) {
			case NotifyCollectionChangedAction.Add:
			case NotifyCollectionChangedAction.Remove:
			case NotifyCollectionChangedAction.Replace:
				if (e.OldItems is not null) {
					foreach (T item in e.OldItems)
						Remove(item);
				}
				if (e.NewItems is not null) {
					foreach (T item in e.NewItems)
						TryAdd(item);
				}
				break;

			case NotifyCollectionChangedAction.Move:
				break;

			case NotifyCollectionChangedAction.Reset:
				visibleSet.Clear();
				visible.Clear();
				Refresh();
				break;
			}
		}
	}
}
