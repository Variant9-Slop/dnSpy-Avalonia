//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace Microsoft.VisualStudio.Language.Intellisense {
	/// <summary>
	/// A read-only view of an observable list that can show only the items matching a filter.
	/// </summary>
	/// <typeparam name="T">Type of the items</typeparam>
	public class FilteredObservableCollection<T> : IList, IList<T>, INotifyCollectionChanged {
		private IList<T> _underlyingList;
		private bool _isFiltering = false;
		private Predicate<T> _filterPredicate;
		private List<T> _filteredList = new List<T>();

		/// <summary>
		/// Initializes a new instance of <see cref="FilteredObservableCollection{T}"/>.
		/// </summary>
		/// <param name="underlyingList">The list to view. It must implement <see cref="IList"/> and <see cref="INotifyCollectionChanged"/>.</param>
		public FilteredObservableCollection(IList<T> underlyingList) {
			if (underlyingList == null)
				throw new ArgumentNullException(nameof(underlyingList));
			if (!(underlyingList is INotifyCollectionChanged))
				throw new ArgumentException("Underlying collection must implement INotifyCollectionChanged", nameof(underlyingList));
			if (!(underlyingList is IList))
				throw new ArgumentException("Underlying collection must implement IList", nameof(underlyingList));

			_underlyingList = underlyingList;
			((INotifyCollectionChanged)_underlyingList).CollectionChanged += this.OnUnderlyingList_CollectionChanged;
		}

		/// <inheritdoc/>
		public int Add(object value) {
			throw new InvalidOperationException("FilteredObservableCollections are read-only");
		}

		/// <inheritdoc/>
		public bool Contains(object value) {
			return ((IList<T>)this).Contains((T)value);
		}

		/// <inheritdoc/>
		public int IndexOf(object value) {
			return ((IList<T>)this).IndexOf((T)value);
		}

		/// <inheritdoc/>
		public void Insert(int index, object value) {
			throw new InvalidOperationException("FilteredObservableCollections are read-only");
		}

		/// <inheritdoc/>
		public bool IsFixedSize {
			get { return false; }
		}

		/// <inheritdoc/>
		public void Remove(object value) {
			throw new InvalidOperationException("FilteredObservableCollections are read-only");
		}

		object IList.this[int index] {
			get {
				return ((IList<T>)this)[index];
			}
			set {
				throw new InvalidOperationException("FilteredObservableCollections are read-only");
			}
		}

		/// <inheritdoc/>
		public void CopyTo(Array array, int index) {
			if (_isFiltering) {
				if ((array.Length - index) < this.Count) {
					throw new ArgumentException("Array not big enough", nameof(array));
				}

				int i = index;
				foreach (var item in _filteredList) {
					array.SetValue(item, i);
					i++;
				}
			}
			else {
				((IList)_underlyingList).CopyTo(array, index);
			}
		}

		/// <inheritdoc/>
		public bool IsSynchronized {
			get { return false; }
		}

		/// <inheritdoc/>
		public object SyncRoot {
			get {
				if (_isFiltering)
					return ((IList)_filteredList).SyncRoot;
				else
					return ((IList)_underlyingList).SyncRoot;
			}
		}

		/// <inheritdoc/>
		public int IndexOf(T item) {
			if (_isFiltering)
				return _filteredList.IndexOf(item);
			else
				return _underlyingList.IndexOf(item);
		}

		/// <inheritdoc/>
		public void Insert(int index, T item) {
			throw new InvalidOperationException("FilteredObservableCollections are read-only");
		}

		/// <inheritdoc/>
		public void RemoveAt(int index) {
			throw new InvalidOperationException("FilteredObservableCollections are read-only");
		}

		/// <inheritdoc/>
		public T this[int index] {
			get {
				if (_isFiltering)
					return _filteredList[index];
				else
					return _underlyingList[index];
			}
			set {
				throw new InvalidOperationException("FilteredObservableCollections are read-only");
			}
		}

		/// <inheritdoc/>
		public void Add(T item) {
			throw new InvalidOperationException("FilteredObservableCollections are read-only");
		}

		/// <inheritdoc/>
		public void Clear() {
			throw new InvalidOperationException("FilteredObservableCollections are read-only");
		}

		/// <inheritdoc/>
		public bool Contains(T item) {
			if (_isFiltering)
				return _filteredList.Contains(item);
			else
				return _underlyingList.Contains(item);
		}

		/// <inheritdoc/>
		public void CopyTo(T[] array, int arrayIndex) {
			if (_isFiltering)
				_filteredList.CopyTo(array, arrayIndex);
			else
				_underlyingList.CopyTo(array, arrayIndex);
		}

		/// <inheritdoc/>
		public int Count {
			get {
				if (_isFiltering)
					return _filteredList.Count;
				else
					return _underlyingList.Count;
			}
		}

		/// <inheritdoc/>
		public bool IsReadOnly {
			get { return true; }
		}

		/// <inheritdoc/>
		public bool Remove(T item) {
			throw new InvalidOperationException("FilteredObservableCollections are read-only");
		}

		/// <inheritdoc/>
		public IEnumerator<T> GetEnumerator() {
			if (_isFiltering)
				return _filteredList.GetEnumerator();
			else
				return _underlyingList.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator() {
			if (_isFiltering)
				return ((IEnumerable)_filteredList).GetEnumerator();
			else
				return ((IEnumerable)_underlyingList).GetEnumerator();
		}

		/// <summary>
		/// Occurs when the visible items change.
		/// </summary>
		public event NotifyCollectionChangedEventHandler CollectionChanged;

		/// <summary>
		/// Shows only the items of the underlying list that match <paramref name="filterPredicate"/>.
		/// </summary>
		/// <param name="filterPredicate">The filter.</param>
		public void Filter(Predicate<T> filterPredicate) {
			if (filterPredicate == null)
				throw new ArgumentNullException(nameof(filterPredicate));

			_filterPredicate = filterPredicate;
			_isFiltering = true;
			this.UpdateFilteredItems();
			this.RaiseCollectionChanged();
		}

		/// <summary>
		/// Shows all items of the underlying list again.
		/// </summary>
		public void StopFiltering() {
			if (_isFiltering) {
				_filterPredicate = null;
				_isFiltering = false;
				this.UpdateFilteredItems();
				this.RaiseCollectionChanged();
			}
		}

		private void OnUnderlyingList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
			UpdateFilteredItems();
			this.RaiseCollectionChanged();
		}

		private void RaiseCollectionChanged() {
			NotifyCollectionChangedEventHandler tempHandler = this.CollectionChanged;
			if (tempHandler != null) {
				tempHandler(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
			}
		}

		private void UpdateFilteredItems() {
			_filteredList.Clear();
			if (_isFiltering) {
				foreach (T underlyingItem in _underlyingList) {
					if (_filterPredicate(underlyingItem)) {
						_filteredList.Add(underlyingItem);
					}
				}
			}
		}
	}
}
