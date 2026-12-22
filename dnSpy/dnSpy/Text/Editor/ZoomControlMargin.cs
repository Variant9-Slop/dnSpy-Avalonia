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
using dnSpy.Contracts.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor {
	[Export(typeof(IAvaloniaTextViewMarginProvider))]
	[MarginContainer(PredefinedMarginNames.BottomControl)]
	[Name(PredefinedMarginNames.ZoomControl)]
	[ContentType(ContentTypes.Text)]
	[TextViewRole(PredefinedTextViewRoles.Zoomable)]
	[Order(Before = PredefinedMarginNames.HorizontalScrollBarContainer)]
	sealed class ZoomControlMarginProvider : IAvaloniaTextViewMarginProvider {
		readonly IEditorOperationsFactoryService editorOperationsFactoryService;

		[ImportingConstructor]
		ZoomControlMarginProvider(IEditorOperationsFactoryService editorOperationsFactoryService) => this.editorOperationsFactoryService = editorOperationsFactoryService;

		public IAvaloniaTextViewMargin? CreateMargin(IAvaloniaTextViewHost wpfTextViewHost, IAvaloniaTextViewMargin marginContainer) =>
			new ZoomControlMargin(wpfTextViewHost, editorOperationsFactoryService.GetEditorOperations(wpfTextViewHost.TextView));
	}

	// An editable combo box with the zoom levels. Its text is the text view's zoom level.
	sealed class ZoomControlMargin : ComboBox, IAvaloniaTextViewMargin {
		public bool Enabled => wpfTextViewHost.TextView.Options.IsZoomControlEnabled() && wpfTextViewHost.TextView.Options.IsHorizontalScrollBarEnabled();
		public double MarginSize => IsVisible ? Bounds.Height : 0;
		public Control VisualElement => this;
		// Use the combo box's theme
		protected override Type StyleKeyOverride => typeof(ComboBox);

		readonly IAvaloniaTextViewHost wpfTextViewHost;
		readonly IEditorOperations editorOperations;

		public ZoomControlMargin(IAvaloniaTextViewHost wpfTextViewHost, IEditorOperations editorOperations) {
			this.wpfTextViewHost = wpfTextViewHost ?? throw new ArgumentNullException(nameof(wpfTextViewHost));
			this.editorOperations = editorOperations ?? throw new ArgumentNullException(nameof(editorOperations));

			IsVisibleInWindowChanged += ZoomControlMargin_IsVisibleChanged;
			wpfTextViewHost.TextView.Options.OptionChanged += Options_OptionChanged;

			IsEditable = true;
			ItemsSource = zoomLevels;
			// The drop-down shows the numbers; the text box shows the selected one as a percentage
			TextSearch.SetTextBinding(this, CompiledBinding.Create<double, double>(a => a, converter: zoomLevelConverter, converterCulture: CultureInfo.CurrentUICulture));
			// Its items have no space above and below the text
			Styles.Add(new Style(a => a.OfType<ComboBoxItem>()) { Setters = { new Setter(PaddingProperty, new Thickness(4, 0)) } });
			MinHeight = 0;
			Margin = new Thickness(0);
			// The box is only as high as the scroll bar, which leaves no room above and below the text
			Padding = new Thickness(4, 0);
			Width = 60;
			UpdateVisibility();
		}

		void UpdateVisibility() => IsVisible = Enabled;

		static readonly double[] zoomLevels = new double[] { 20, 50, 70, 100, 150, 200, 400 };

		public ITextViewMargin? GetTextViewMargin(string marginName) =>
			StringComparer.OrdinalIgnoreCase.Equals(PredefinedMarginNames.ZoomControl, marginName) ? this : null;

		void Options_OptionChanged(object? sender, EditorOptionChangedEventArgs e) {
			if (e.OptionId == DefaultTextViewHostOptions.ZoomControlName || e.OptionId == DefaultTextViewHostOptions.HorizontalScrollBarName)
				UpdateVisibility();
			else if (!Enabled) {
				// Ignore all other options
			}
			else if (e.OptionId == DefaultAvaloniaViewOptions.ZoomLevelName)
				UpdateTextWithZoomLevel();
		}

		double TextViewZoomLevel {
			get => wpfTextViewHost.TextView.ZoomLevel;
			set {
				if (wpfTextViewHost.TextView.Options.IsOptionDefined(DefaultAvaloniaViewOptions.ZoomLevelId, true))
					wpfTextViewHost.TextView.Options.SetOptionValue(DefaultAvaloniaViewOptions.ZoomLevelId, value);
				else
					editorOperations.ZoomTo(value);
			}
		}

		protected override void OnGotFocus(FocusChangedEventArgs e) {
			base.OnGotFocus(e);
			originalZoomLevel = TextViewZoomLevel;
		}
		double? originalZoomLevel;

		protected override void OnLostFocus(FocusChangedEventArgs e) {
			base.OnLostFocus(e);
			originalZoomLevel = null;
			UpdateTextWithZoomLevel();
		}

		protected override void OnKeyDown(KeyEventArgs e) {
			if (Enabled) {
				if (e.KeyModifiers == KeyModifiers.None && e.Key == Key.Enter) {
					TryUpdateZoomLevel();
					IsDropDownOpen = false;
					wpfTextViewHost.TextView.VisualElement.Focus();
					e.Handled = true;
					return;
				}
				if (e.KeyModifiers == KeyModifiers.None && e.Key == Key.Escape) {
					Debug2.Assert(originalZoomLevel is not null);
					if (originalZoomLevel is not null)
						TextViewZoomLevel = originalZoomLevel.Value;
					UpdateTextWithZoomLevel();
					IsDropDownOpen = false;
					wpfTextViewHost.TextView.VisualElement.Focus();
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
		static readonly ZoomLevelConverter zoomLevelConverter = new ZoomLevelConverter();

		event EventHandler? IsVisibleInWindowChanged;

		protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
			base.OnAttachedToVisualTree(e);
			IsVisibleInWindowChanged?.Invoke(this, EventArgs.Empty);
		}

		protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
			base.OnDetachedFromVisualTree(e);
			IsVisibleInWindowChanged?.Invoke(this, EventArgs.Empty);
		}

		void ZoomControlMargin_IsVisibleChanged(object? sender, EventArgs e) {
			if (IsVisible) {
				originalZoomLevel = null;
				RegisterEvents();
				UpdateTextWithZoomLevel();

				// The combobox is too tall, but I want to use the style from the UI.Wpf dll
				if (horizontalScrollBarMargin is null) {
					horizontalScrollBarMargin = wpfTextViewHost.GetTextViewMargin(PredefinedMarginNames.HorizontalScrollBar);
					Debug2.Assert(horizontalScrollBarMargin is not null);
					if (horizontalScrollBarMargin is not null)
						horizontalScrollBarMargin.VisualElement.SizeChanged += VisualElement_SizeChanged;
				}
				if (horizontalScrollBarMargin is not null)
					Height = horizontalScrollBarMargin.VisualElement.Height;
			}
			else
				UnregisterEvents();
		}
		IAvaloniaTextViewMargin? horizontalScrollBarMargin;

		void VisualElement_SizeChanged(object? sender, SizeChangedEventArgs e) =>
			Height = e.NewSize.Height;

		void TextView_ZoomLevelChanged(object? sender, ZoomLevelChangedEventArgs e) => UpdateTextWithZoomLevel();
		void UpdateTextWithZoomLevel() {
			var s = zoomLevelConverter.Convert(TextViewZoomLevel, typeof(string), null, CultureInfo.CurrentUICulture) as string;
			Text = s ?? TextViewZoomLevel.ToString("F0");
		}

		bool TryUpdateZoomLevel() {
			double? newValue = zoomLevelConverter.ConvertBack(Text, typeof(double), null, CultureInfo.CurrentUICulture) as double?;
			if (newValue is null || newValue.Value < ZoomConstants.MinZoom || newValue.Value > ZoomConstants.MaxZoom)
				return false;
			TextViewZoomLevel = newValue.Value;
			return true;
		}

		bool hasRegisteredEvents;
		void RegisterEvents() {
			if (hasRegisteredEvents)
				return;
			if (wpfTextViewHost.IsClosed)
				return;
			hasRegisteredEvents = true;
			wpfTextViewHost.TextView.ZoomLevelChanged += TextView_ZoomLevelChanged;
		}

		void UnregisterEvents() {
			hasRegisteredEvents = false;
			wpfTextViewHost.TextView.ZoomLevelChanged -= TextView_ZoomLevelChanged;
		}

		public void Dispose() {
			IsVisibleInWindowChanged -= ZoomControlMargin_IsVisibleChanged;
			wpfTextViewHost.TextView.Options.OptionChanged -= Options_OptionChanged;
			if (horizontalScrollBarMargin is not null)
				horizontalScrollBarMargin.VisualElement.SizeChanged -= VisualElement_SizeChanged;
			UnregisterEvents();
		}
	}
}
