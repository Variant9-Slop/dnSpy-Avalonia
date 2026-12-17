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
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Operations;
using dnSpy.Contracts.Themes;
using TE = dnSpy.Text.Editor;
using VSTE = Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor {
	sealed class WpfHexViewHostImpl : WpfHexViewHost {
		public override bool IsClosed => isClosed;
		bool isClosed;
		public override WpfHexView HexView { get; }
		public override event EventHandler? Closed;
		public override TemplatedControl HostControl => contentControl;

		readonly ContentControl contentControl;
		readonly WpfHexViewMargin[] containerMargins;
		readonly Grid grid;
		readonly LayoutTransformControl zoomControl;
		readonly HexEditorOperationsFactoryService editorOperationsFactoryService;
		readonly IThemeService themeService;

		public WpfHexViewHostImpl(WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider, WpfHexView wpfHexView, HexEditorOperationsFactoryService editorOperationsFactoryService, IThemeService themeService, bool setFocus) {
			if (wpfHexViewMarginProviderCollectionProvider is null)
				throw new ArgumentNullException(nameof(wpfHexViewMarginProviderCollectionProvider));
			contentControl = new ContentControl();
			this.editorOperationsFactoryService = editorOperationsFactoryService ?? throw new ArgumentNullException(nameof(editorOperationsFactoryService));
			this.themeService = themeService;
			grid = CreateGrid();
			HexView = wpfHexView ?? throw new ArgumentNullException(nameof(wpfHexView));
			contentControl.Focusable = false;
			contentControl.Content = grid;
			contentControl.PointerWheelChanged += ContentControl_PointerWheelChanged;

			themeService.ThemeChanged += ThemeService_ThemeChanged;
			HexView.BackgroundBrushChanged += HexView_BackgroundBrushChanged;
			UpdateIsInContrastMode();
			UpdateBackground();

			containerMargins = new WpfHexViewMargin[5];
			containerMargins[0] = CreateContainerMargin(wpfHexViewMarginProviderCollectionProvider, PredefinedHexMarginNames.Top, true, 0, 0, 3);
			containerMargins[1] = CreateContainerMargin(wpfHexViewMarginProviderCollectionProvider, PredefinedHexMarginNames.Bottom, true, 2, 0, 2);
			containerMargins[2] = CreateContainerMargin(wpfHexViewMarginProviderCollectionProvider, PredefinedHexMarginNames.BottomRightCorner, true, 2, 2, 1);
			containerMargins[3] = CreateContainerMargin(wpfHexViewMarginProviderCollectionProvider, PredefinedHexMarginNames.Left, false, 1, 0, 1);
			containerMargins[4] = CreateContainerMargin(wpfHexViewMarginProviderCollectionProvider, PredefinedHexMarginNames.Right, false, 1, 2, 1);
			// The view is shown scaled by its zoom level, which the margins don't use
			zoomControl = new LayoutTransformControl {
				Child = HexView.VisualElement,
				LayoutTransform = TE.WpfTextView.CreateZoomTransform(HexView.ZoomLevel / 100),
			};
			HexView.ZoomLevelChanged += HexView_ZoomLevelChanged;
			Add(zoomControl, 1, 1, 1);
			HexView.SetContainer(grid);
			Debug2.Assert(!containerMargins.Any(a => a is null));

			if (setFocus) {
				Dispatcher.UIThread.Post(() => {
					if (!HexView.IsClosed)
						HexView.VisualElement.Focus();
				}, DispatcherPriority.Render);
			}
		}

		void HexView_ZoomLevelChanged(object? sender, VSTE.ZoomLevelChangedEventArgs e) => zoomControl.LayoutTransform = e.ZoomTransform;

		void ThemeService_ThemeChanged(object? sender, ThemeChangedEventArgs e) => UpdateIsInContrastMode();

		void UpdateIsInContrastMode() =>
			HexView.Options.GlobalOptions.SetOptionValue(DefaultHexViewHostOptions.IsInContrastModeId, themeService.Theme.IsHighContrast);

		WpfHexViewMargin CreateContainerMargin(WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider, string name, bool isHorizontal, int row, int column, int columnSpan) {
			var margin = new WpfHexViewContainerMargin(wpfHexViewMarginProviderCollectionProvider, this, name, isHorizontal);
			Add(margin.VisualElement, row, column, columnSpan);
			margin.VisualElement.AddHandler(InputElement.PointerPressedEvent, Margin_VisualElement_PointerPressed, RoutingStrategies.Bubble, true);
			return margin;
		}

		void Margin_VisualElement_PointerPressed(object? sender, PointerPressedEventArgs e) {
			if (!contentControl.IsKeyboardFocusWithin)
				HexView.VisualElement.Focus();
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

		void HexView_BackgroundBrushChanged(object? sender, VSTE.BackgroundBrushChangedEventArgs e) => UpdateBackground();
		void UpdateBackground() => grid.Background = HexView.Background;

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

		public override void Close() {
			if (IsClosed)
				throw new InvalidOperationException();
			HexView.Close();
			isClosed = true;
			Closed?.Invoke(this, EventArgs.Empty);
			themeService.ThemeChanged -= ThemeService_ThemeChanged;
			HexView.BackgroundBrushChanged -= HexView_BackgroundBrushChanged;
			HexView.ZoomLevelChanged -= HexView_ZoomLevelChanged;
			foreach (var margin in containerMargins) {
				margin.VisualElement.RemoveHandler(InputElement.PointerPressedEvent, Margin_VisualElement_PointerPressed);
				margin.Dispose();
			}
		}

		public override WpfHexViewMargin? GetHexViewMargin(string marginName) {
			foreach (var margin in containerMargins) {
				if (margin is null)
					continue;
				if (margin.GetHexViewMargin(marginName) is WpfHexViewMargin result)
					return result;
			}
			return null;
		}

		// Windows' default number of lines per wheel notch; Avalonia doesn't expose the system setting
		static int GetScrollWheelLines() => 3;

		// Delta is 1.0 per wheel notch
		void ContentControl_PointerWheelChanged(object? sender, PointerWheelEventArgs e) {
			if (!IsClosed && !e.Handled) {
				e.Handled = true;
				var delta = e.Delta.Y;
				if (delta == 0)
					return;

				if ((e.KeyModifiers & KeyModifiers.Control) != 0 && CanMouseWheelZoom) {
					int notches = TakeWholeUnits(ref wheelZoomNotches, delta);
					var editorOperations = editorOperationsFactoryService.GetEditorOperations(HexView);
					for (int i = 0; i < notches; i++)
						editorOperations.ZoomIn();
					for (int i = 0; i > notches; i--)
						editorOperations.ZoomOut();
				}
				else if ((e.KeyModifiers & KeyModifiers.Shift) != 0) {
					var pixelCount = -delta * HexView.FormattedLineSource.ColumnWidth * 10;
					HexView.ViewScroller.ScrollViewportHorizontallyByPixels(pixelCount);
				}
				else {
					int lines = GetScrollWheelLines();
					var direction = delta < 0 ? VSTE.ScrollDirection.Down : VSTE.ScrollDirection.Up;
					if (lines >= 0)
						HexView.ViewScroller.ScrollViewportVerticallyByLines(direction, Math.Abs(TakeWholeUnits(ref wheelScrollLines, delta * lines)));
					else
						HexView.ViewScroller.ScrollViewportVerticallyByPage(direction);
				}
			}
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
			HexView.Options.IsMouseWheelZoomEnabled() &&
			HexView.Roles.Contains(PredefinedHexViewRoles.Zoomable);
	}
}
