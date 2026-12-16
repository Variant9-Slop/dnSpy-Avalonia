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
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace dnSpy.Contracts.MVVM {
	/// <summary>
	/// Adds column sorting code to a <see cref="TableView"/>. The VM gets notified when a column is clicked
	/// and it sorts its list. A column header is clicked when a <see cref="Button"/> in its template raises
	/// <see cref="Button.ClickEvent"/>.
	/// </summary>
	public sealed class GridViewColumnSorter {
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
		public static readonly AttachedProperty<IGridViewColumnDescsProvider> ColumnProviderProperty = AvaloniaProperty.RegisterAttached<GridViewColumnSorter, TableView, IGridViewColumnDescsProvider>(
			"ColumnProvider");
		public static void SetColumnProvider(TableView element, IGridViewColumnDescsProvider value) => element.SetValue(ColumnProviderProperty, value);
		public static IGridViewColumnDescsProvider GetColumnProvider(TableView element) => element.GetValue(ColumnProviderProperty);

		public static readonly AttachedProperty<GridViewSortDirection> GridViewSortDirectionProperty = AvaloniaProperty.RegisterAttached<GridViewColumnSorter, TableViewColumn, GridViewSortDirection>(
			"GridViewSortDirection", GridViewSortDirection.Default);
		public static void SetGridViewSortDirection(TableViewColumn element, GridViewSortDirection value) => element.SetValue(GridViewSortDirectionProperty, value);
		public static GridViewSortDirection GetGridViewSortDirection(TableViewColumn element) => element.GetValue(GridViewSortDirectionProperty);

		public static readonly AttachedProperty<int> IdProperty = AvaloniaProperty.RegisterAttached<GridViewColumnSorter, TableViewColumn, int>(
			"Id", int.MinValue);
		public static void SetId(TableViewColumn element, int value) => element.SetValue(IdProperty, value);
		public static int GetId(TableViewColumn element) => element.GetValue(IdProperty);
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member

		static readonly AttachedProperty<GridViewColumnSorter?> GridViewColumnSorterInstanceProperty = AvaloniaProperty.RegisterAttached<GridViewColumnSorter, TableView, GridViewColumnSorter?>(
			"GridViewColumnSorterInstance");

		static GridViewColumnSorter() => ColumnProviderProperty.Changed.AddClassHandler<TableView>(ColumnProviderPropertyChangedCallback);

		readonly TableView listView;
		readonly Dictionary<TableViewColumn, GridViewColumnDesc> toDesc;
		readonly Dictionary<int, GridViewColumnDesc> idToDesc;
		IGridViewColumnDescsProvider? descsProvider;

		GridViewColumnSorter(TableView listView) {
			this.listView = listView;
			toDesc = new Dictionary<TableViewColumn, GridViewColumnDesc>();
			idToDesc = new Dictionary<int, GridViewColumnDesc>();
		}

		static GridViewColumnSorter GetInstance(TableView listView) {
			var inst = listView.GetValue(GridViewColumnSorterInstanceProperty);
			if (inst is null) {
				inst = new GridViewColumnSorter(listView);
				listView.SetValue(GridViewColumnSorterInstanceProperty, inst);
			}
			return inst;
		}

		static void ColumnProviderPropertyChangedCallback(TableView d, AvaloniaPropertyChangedEventArgs e) {
			var sorter = GetInstance(d);
			sorter.Initialize((IGridViewColumnDescsProvider)e.NewValue!);
		}

		void Initialize(IGridViewColumnDescsProvider descsProvider) {
			if (descsProvider is null)
				return;
			Debug2.Assert(this.descsProvider is null);
			this.descsProvider = descsProvider;
			descsProvider.Descs.SortedColumnChanged += OnSortedColumnChanged;
			listView.AddHandler(Button.ClickEvent, ListView_Click);

			listView.Columns.CollectionChanged += GridView_Columns_CollectionChanged;

			var cols = listView.Columns;
			foreach (var desc in descsProvider.Descs.Columns)
				idToDesc.Add(desc.Id, desc);
			foreach (var col in cols)
				AddColumn(col);

			UpdateColumns();
		}

		void AddColumn(TableViewColumn col) {
			int colId = GetId(col);
			if (!idToDesc.TryGetValue(colId, out var desc))
				throw new InvalidOperationException("Missing GridViewColumn Id");
			toDesc.Add(col, desc);
			col.Header = desc.Name;
		}

		void GridView_Columns_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) {
			Debug2.Assert(descsProvider is not null);
			// A binding can set the provider before XAML has added the columns
			if (e.Action == NotifyCollectionChangedAction.Add) {
				foreach (TableViewColumn col in e.NewItems!)
					AddColumn(col);
				UpdateColumns();
				return;
			}
			var columns = listView.Columns;
			Debug.Assert(columns.Count == descsProvider.Descs.Columns.Length);
			descsProvider.Descs.Columns = columns.Select(a => toDesc[a]).ToArray();
		}

		void OnSortedColumnChanged(object? sender, EventArgs e) {
			Debug.Assert(descsProvider?.Descs == sender);
			UpdateColumns();
		}

		void ListView_Click(object? sender, RoutedEventArgs e) {
			var column = (e.Source as Visual)?.FindAncestorOfType<TableViewColumnHeader>(includeSelf: true)?.Column;
			if (column is null || !toDesc.TryGetValue(column, out var desc))
				return;
			e.Handled = true;
			UpdateSortedColumn(desc);
		}

		void UpdateSortedColumn(GridViewColumnDesc desc) {
			Debug2.Assert(descsProvider is not null);
			if (!desc.CanBeSorted)
				return;
			var sortedColumn = descsProvider.Descs.SortedColumn;
			var sortDir = GetGridViewSortDirection(sortedColumn.Column == desc ? sortedColumn.Direction : GridViewSortDirection.Default);
			descsProvider.Descs.SortedColumn = new GridViewSortedColumn(sortDir == GridViewSortDirection.Default ? null : desc, sortDir);
		}

		static GridViewSortDirection GetGridViewSortDirection(GridViewSortDirection direction) {
			switch (direction) {
			case GridViewSortDirection.Default:
				return GridViewSortDirection.Ascending;

			case GridViewSortDirection.Ascending:
				return GridViewSortDirection.Descending;

			case GridViewSortDirection.Descending:
				return GridViewSortDirection.Default;

			default:
				throw new InvalidOperationException();
			}
		}

		void UpdateColumns() {
			Debug2.Assert(descsProvider is not null);

			var cols = listView.Columns;
			var sortedColumn = descsProvider.Descs.SortedColumn;
			foreach (var col in cols) {
				var desc = toDesc[col];
				var dir = sortedColumn.Column == desc ? sortedColumn.Direction : GridViewSortDirection.Default;
				SetGridViewSortDirection(col, dir);
			}
		}
	}
}
