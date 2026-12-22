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
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Styling;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Operations;
using TE = dnSpy.Text.Editor;
using VSTE = Microsoft.VisualStudio.Text.Editor;
using VSUTIL = Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor {
	[Export(typeof(WpfHexViewMarginProvider))]
	[VSTE.MarginContainer(PredefinedHexMarginNames.BottomControl)]
	[VSUTIL.Name(PredefinedHexMarginNames.ZoomControl)]
	[VSTE.TextViewRole(PredefinedHexViewRoles.Zoomable)]
	[VSUTIL.Order(Before = PredefinedHexMarginNames.HorizontalScrollBarContainer)]
	sealed class ZoomControlMarginProvider : WpfHexViewMarginProvider {
		readonly HexEditorOperationsFactoryService editorOperationsFactoryService;

		[ImportingConstructor]
		ZoomControlMarginProvider(HexEditorOperationsFactoryService editorOperationsFactoryService) => this.editorOperationsFactoryService = editorOperationsFactoryService;

		public override WpfHexViewMargin? CreateMargin(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer) =>
			new ZoomControlMargin(wpfHexViewHost, editorOperationsFactoryService.GetEditorOperations(wpfHexViewHost.HexView));
	}

	sealed class ZoomControlMargin : WpfHexViewMargin {
		public override bool Enabled => wpfHexViewHost.HexView.Options.IsZoomControlEnabled() && wpfHexViewHost.HexView.Options.IsHorizontalScrollBarEnabled();
		public override double MarginSize => zoomControl.IsVisible ? zoomControl.Bounds.Height : 0;
		public override Control VisualElement => zoomControl;

		// An editable combo box with the zoom levels
		sealed class TheZoomControl : ComboBox {
			// The combo box theme is used
			protected override Type StyleKeyOverride => typeof(ComboBox);

			static readonly double[] zoomLevels = new double[] { 20, 50, 70, 100, 150, 200, 400 };

			readonly ZoomControlMargin owner;
			public TheZoomControl(ZoomControlMargin owner) {
				this.owner = owner;
				IsEditable = true;
				ItemsSource = zoomLevels;
				// The drop-down shows the numbers; the text box shows the selected one as a percentage
				TextSearch.SetTextBinding(this, CompiledBinding.Create<double, double>(a => a, converter: zoomLevelConverter, converterCulture: CultureInfo.CurrentUICulture));
				// Its items have no space above and below the text
				Styles.Add(new Style(a => a.OfType<ComboBoxItem>()) { Setters = { new Setter(PaddingProperty, new Thickness(4, 0)) } });
				IsVisibleInWindowChanged += ZoomControlMargin_IsVisibleInWindowChanged;
			}

			// Raised when the control is added to or removed from a window, or when its own IsVisible changes
			event EventHandler? IsVisibleInWindowChanged;

			protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
				base.OnAttachedToVisualTree(e);
				IsVisibleInWindowChanged?.Invoke(this, EventArgs.Empty);
			}

			protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
				base.OnDetachedFromVisualTree(e);
				IsVisibleInWindowChanged?.Invoke(this, EventArgs.Empty);
			}

			double HexViewZoomLevel {
				get => owner.wpfHexViewHost.HexView.ZoomLevel;
				set {
					if (owner.wpfHexViewHost.HexView.Options.IsOptionDefined(DefaultWpfHexViewOptions.ZoomLevelId, true))
						owner.wpfHexViewHost.HexView.Options.SetOptionValue(DefaultWpfHexViewOptions.ZoomLevelId, value);
					else
						owner.editorOperations.ZoomTo(value);
				}
			}

			protected override void OnGotFocus(FocusChangedEventArgs e) {
				base.OnGotFocus(e);
				originalZoomLevel = HexViewZoomLevel;
			}
			double? originalZoomLevel;

			protected override void OnLostFocus(FocusChangedEventArgs e) {
				base.OnLostFocus(e);
				originalZoomLevel = null;
				UpdateTextWithZoomLevel();
			}

			protected override void OnKeyDown(KeyEventArgs e) {
				if (owner.Enabled) {
					if (e.KeyModifiers == KeyModifiers.None && e.Key == Key.Enter) {
						TryUpdateZoomLevel();
						IsDropDownOpen = false;
						owner.wpfHexViewHost.HexView.VisualElement.Focus();
						e.Handled = true;
						return;
					}
					if (e.KeyModifiers == KeyModifiers.None && e.Key == Key.Escape) {
						Debug2.Assert(originalZoomLevel is not null);
						if (originalZoomLevel is not null)
							HexViewZoomLevel = originalZoomLevel.Value;
						UpdateTextWithZoomLevel();
						IsDropDownOpen = false;
						owner.wpfHexViewHost.HexView.VisualElement.Focus();
						e.Handled = true;
						return;
					}
				}

				base.OnKeyDown(e);
			}

			// The base class updates the text when the selected item changes
			protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) {
				base.OnPropertyChanged(change);
				if (change.Property == SelectedItemProperty)
					TryUpdateZoomLevel();
				else if (change.Property == IsVisibleProperty)
					IsVisibleInWindowChanged?.Invoke(this, EventArgs.Empty);
			}

			static readonly TE.ZoomLevelConverter zoomLevelConverter = new TE.ZoomLevelConverter();

			void ZoomControlMargin_IsVisibleInWindowChanged(object? sender, EventArgs e) {
				if (IsVisible) {
					originalZoomLevel = null;
					owner.RegisterEvents();
					UpdateTextWithZoomLevel();

					// The combobox is too tall, so it gets the height of the horizontal scroll bar
					if (horizontalScrollBarMargin is null) {
						horizontalScrollBarMargin = owner.wpfHexViewHost.GetHexViewMargin(PredefinedHexMarginNames.HorizontalScrollBar);
						Debug2.Assert(horizontalScrollBarMargin is not null);
						if (horizontalScrollBarMargin is not null)
							horizontalScrollBarMargin.VisualElement.SizeChanged += VisualElement_SizeChanged;
					}
					if (horizontalScrollBarMargin is not null)
						Height = horizontalScrollBarMargin.VisualElement.Height;
				}
				else
					owner.UnregisterEvents();
			}
			WpfHexViewMargin? horizontalScrollBarMargin;

			void VisualElement_SizeChanged(object? sender, SizeChangedEventArgs e) =>
				Height = e.NewSize.Height;

			public void UpdateTextWithZoomLevel() {
				var s = zoomLevelConverter.Convert(HexViewZoomLevel, typeof(string), null, CultureInfo.CurrentUICulture) as string;
				Text = s ?? HexViewZoomLevel.ToString("F0");
			}

			bool TryUpdateZoomLevel() {
				double? newValue = zoomLevelConverter.ConvertBack(Text, typeof(double), null, CultureInfo.CurrentUICulture) as double?;
				if (newValue is null || newValue.Value < VSTE.ZoomConstants.MinZoom || newValue.Value > VSTE.ZoomConstants.MaxZoom)
					return false;
				HexViewZoomLevel = newValue.Value;
				return true;
			}

			public void Dispose() {
				IsVisibleInWindowChanged -= ZoomControlMargin_IsVisibleInWindowChanged;
				if (horizontalScrollBarMargin is not null)
					horizontalScrollBarMargin.VisualElement.SizeChanged -= VisualElement_SizeChanged;
			}
		}

		readonly TheZoomControl zoomControl;
		readonly WpfHexViewHost wpfHexViewHost;
		readonly HexEditorOperations editorOperations;

		public ZoomControlMargin(WpfHexViewHost wpfHexViewHost, HexEditorOperations editorOperations) {
			zoomControl = new TheZoomControl(this);
			this.wpfHexViewHost = wpfHexViewHost ?? throw new ArgumentNullException(nameof(wpfHexViewHost));
			this.editorOperations = editorOperations ?? throw new ArgumentNullException(nameof(editorOperations));

			wpfHexViewHost.HexView.Options.OptionChanged += Options_OptionChanged;

			zoomControl.MinHeight = 0;
			zoomControl.Margin = new Thickness(0);
			// The box is only as high as the scroll bar, which leaves no room above and below the text
			zoomControl.Padding = new Thickness(4, 0);
			zoomControl.Width = 60;
			UpdateVisibility();
		}

		void UpdateVisibility() => zoomControl.IsVisible = Enabled;

		public override HexViewMargin? GetHexViewMargin(string marginName) =>
			StringComparer.OrdinalIgnoreCase.Equals(PredefinedHexMarginNames.ZoomControl, marginName) ? this : null;

		void Options_OptionChanged(object? sender, VSTE.EditorOptionChangedEventArgs e) {
			if (e.OptionId == DefaultHexViewHostOptions.ZoomControlName || e.OptionId == DefaultHexViewHostOptions.HorizontalScrollBarName)
				UpdateVisibility();
			else if (!Enabled) {
				// Ignore all other options
			}
			else if (e.OptionId == DefaultWpfHexViewOptions.ZoomLevelName)
				zoomControl.UpdateTextWithZoomLevel();
		}

		void HexView_ZoomLevelChanged(object? sender, VSTE.ZoomLevelChangedEventArgs e) => zoomControl.UpdateTextWithZoomLevel();

		bool hasRegisteredEvents;
		void RegisterEvents() {
			if (hasRegisteredEvents)
				return;
			if (wpfHexViewHost.IsClosed)
				return;
			hasRegisteredEvents = true;
			wpfHexViewHost.HexView.ZoomLevelChanged += HexView_ZoomLevelChanged;
		}

		void UnregisterEvents() {
			hasRegisteredEvents = false;
			wpfHexViewHost.HexView.ZoomLevelChanged -= HexView_ZoomLevelChanged;
		}

		protected override void DisposeCore() {
			zoomControl.Dispose();
			wpfHexViewHost.HexView.Options.OptionChanged -= Options_OptionChanged;
			UnregisterEvents();
		}
	}
}
