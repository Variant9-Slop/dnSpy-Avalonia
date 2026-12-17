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
using System.Diagnostics;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Themes;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Editor {
	sealed class WpfTextViewHost : ContentControl, IDsWpfTextViewHost {
		public bool IsClosed { get; set; }
		IAvaloniaTextView IAvaloniaTextViewHost.TextView => TextView;
		public IDsWpfTextView TextView { get; }
		public event EventHandler? Closed;
		public TemplatedControl HostControl => this;
		protected override Type StyleKeyOverride => typeof(ContentControl);

		readonly IAvaloniaTextViewMargin[] containerMargins;
		readonly Grid grid;
		readonly LayoutTransformControl zoomControl;
		readonly IEditorOperationsFactoryService editorOperationsFactoryService;
		readonly IThemeService themeService;

		public WpfTextViewHost(IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider, IDsWpfTextView wpfTextView, IEditorOperationsFactoryService editorOperationsFactoryService, IThemeService themeService, bool setFocus) {
			if (wpfTextViewMarginProviderCollectionProvider is null)
				throw new ArgumentNullException(nameof(wpfTextViewMarginProviderCollectionProvider));
			this.editorOperationsFactoryService = editorOperationsFactoryService ?? throw new ArgumentNullException(nameof(editorOperationsFactoryService));
			this.themeService = themeService;
			grid = CreateGrid();
			TextView = wpfTextView ?? throw new ArgumentNullException(nameof(wpfTextView));
			Focusable = false;
			Content = grid;

			themeService.ThemeChanged += ThemeService_ThemeChanged;
			TextView.BackgroundBrushChanged += TextView_BackgroundBrushChanged;
			UpdateIsInContrastMode();
			UpdateBackground();

			containerMargins = new IAvaloniaTextViewMargin[5];
			containerMargins[0] = CreateContainerMargin(wpfTextViewMarginProviderCollectionProvider, PredefinedMarginNames.Top, true, 0, 0, 3);
			containerMargins[1] = CreateContainerMargin(wpfTextViewMarginProviderCollectionProvider, PredefinedMarginNames.Bottom, true, 2, 0, 2);
			containerMargins[2] = CreateContainerMargin(wpfTextViewMarginProviderCollectionProvider, PredefinedMarginNames.BottomRightCorner, true, 2, 2, 1);
			containerMargins[3] = CreateContainerMargin(wpfTextViewMarginProviderCollectionProvider, PredefinedMarginNames.Left, false, 1, 0, 1);
			containerMargins[4] = CreateContainerMargin(wpfTextViewMarginProviderCollectionProvider, PredefinedMarginNames.Right, false, 1, 2, 1);
			// The view is shown scaled by its zoom level, which the margins don't use
			zoomControl = new LayoutTransformControl {
				Child = TextView.VisualElement,
				LayoutTransform = WpfTextView.CreateZoomTransform(TextView.ZoomLevel / 100),
			};
			TextView.ZoomLevelChanged += TextView_ZoomLevelChanged;
			Add(zoomControl, 1, 1, 1);
			TextView.SetContainer(grid);
			Debug2.Assert(!containerMargins.Any(a => a is null));

			if (setFocus) {
				Dispatcher.UIThread.Post(() => {
					if (!TextView.IsClosed)
						TextView.VisualElement.Focus();
				}, DispatcherPriority.Render);
			}
		}

		void TextView_ZoomLevelChanged(object? sender, ZoomLevelChangedEventArgs e) => zoomControl.LayoutTransform = e.ZoomTransform;

		void ThemeService_ThemeChanged(object? sender, ThemeChangedEventArgs e) => UpdateIsInContrastMode();

		void UpdateIsInContrastMode() =>
			TextView.Options.GlobalOptions.SetOptionValue(DefaultTextViewHostOptions.IsInContrastModeId, themeService.Theme.IsHighContrast);

		IAvaloniaTextViewMargin CreateContainerMargin(IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider, string name, bool isHorizontal, int row, int column, int columnSpan) {
			var margin = new WpfTextViewContainerMargin(wpfTextViewMarginProviderCollectionProvider, this, name, isHorizontal);
			Add(margin.VisualElement, row, column, columnSpan);
			margin.VisualElement.AddHandler(PointerPressedEvent, Margin_VisualElement_PointerPressed, RoutingStrategies.Bubble, true);
			return margin;
		}

		void Margin_VisualElement_PointerPressed(object? sender, PointerPressedEventArgs e) {
			if (!IsKeyboardFocusWithin)
				TextView.VisualElement.Focus();
		}

		void Add(Control elem, int row, int column, int columnSpan) {
			grid.Children.Add(elem);
			if (row != 0)
				Grid.SetRow(elem, row);
			if (column != 0)
				Grid.SetColumn(elem, column);
			if (columnSpan != 1)
				Grid.SetColumnSpan(elem, columnSpan);
		}

		void TextView_BackgroundBrushChanged(object? sender, BackgroundBrushChangedEventArgs e) => UpdateBackground();
		void UpdateBackground() => grid.Background = TextView.Background;

		static Grid CreateGrid() {
			var grid = new Grid();

			grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength() });
			grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
			grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength() });

			grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength() });
			grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
			grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength() });

			return grid;
		}

		public void Close() {
			if (IsClosed)
				throw new InvalidOperationException();
			TextView.Close();
			IsClosed = true;
			Closed?.Invoke(this, EventArgs.Empty);
			themeService.ThemeChanged -= ThemeService_ThemeChanged;
			TextView.BackgroundBrushChanged -= TextView_BackgroundBrushChanged;
			TextView.ZoomLevelChanged -= TextView_ZoomLevelChanged;
			foreach (var margin in containerMargins) {
				margin.VisualElement.RemoveHandler(PointerPressedEvent, Margin_VisualElement_PointerPressed);
				margin.Dispose();
			}
		}

		public IAvaloniaTextViewMargin? GetTextViewMargin(string marginName) {
			foreach (var margin in containerMargins) {
				if (margin is null)
					continue;
				if (margin.GetTextViewMargin(marginName) is IAvaloniaTextViewMargin result)
					return result;
			}
			return null;
		}

		// Windows' default number of lines per wheel notch; Avalonia doesn't expose the system setting
		static int GetScrollWheelLines() => 3;

		// Delta is 1.0 per wheel notch
		protected override void OnPointerWheelChanged(PointerWheelEventArgs e) {
			if (!IsClosed && !e.Handled) {
				e.Handled = true;
				var delta = e.Delta.Y;
				if (delta == 0)
					return;

				if ((e.KeyModifiers & KeyModifiers.Control) != 0 && CanMouseWheelZoom) {
					int notches = TakeWholeUnits(ref wheelZoomNotches, delta);
					var editorOperations = editorOperationsFactoryService.GetEditorOperations(TextView);
					for (int i = 0; i < notches; i++)
						editorOperations.ZoomIn();
					for (int i = 0; i > notches; i--)
						editorOperations.ZoomOut();
				}
				else if ((e.KeyModifiers & KeyModifiers.Shift) != 0) {
					var pixelCount = -delta * TextView.FormattedLineSource.ColumnWidth * 10;
					TextView.ViewScroller.ScrollViewportHorizontallyByPixels(pixelCount);
				}
				else {
					int lines = GetScrollWheelLines();
					var direction = delta < 0 ? ScrollDirection.Down : ScrollDirection.Up;
					if (lines >= 0)
						TextView.ViewScroller.ScrollViewportVerticallyByLines(direction, Math.Abs(TakeWholeUnits(ref wheelScrollLines, delta * lines)));
					else
						TextView.ViewScroller.ScrollViewportVerticallyByPage(direction);
				}
			}
			else
				base.OnPointerWheelChanged(e);
		}

		// Touchpads and smooth scrolling wheels send fractions of a notch: they're added up until there's a whole line
		// to scroll or notch to zoom. A change of direction discards the remainder.
		double wheelScrollLines, wheelZoomNotches;
		static int TakeWholeUnits(ref double accumulated, double amount) {
			if (Math.Sign(accumulated) == -Math.Sign(amount))
				accumulated = 0;
			accumulated += amount;
			int whole = (int)Math.Round(accumulated, 9);
			accumulated -= whole;
			return whole;
		}

		bool CanMouseWheelZoom =>
			TextView.Options.IsMouseWheelZoomEnabled() &&
			TextView.Roles.Contains(PredefinedTextViewRoles.Zoomable) &&
			TextView.TextDataModel.ContentType.IsOfType(ContentTypes.Text);
	}
}
