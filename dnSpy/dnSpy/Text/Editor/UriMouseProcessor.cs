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
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Properties;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor {
	[Export(typeof(IMouseProcessorProvider))]
	[Name(PredefinedDsMouseProcessorProviders.Uri)]
	[ContentType(ContentTypes.Text)]
	[TextViewRole(PredefinedTextViewRoles.Interactive)]
	sealed class UriMouseProcessorProvider : IMouseProcessorProvider {
		readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;
		readonly IMessageBoxService messageBoxService;

		[ImportingConstructor]
		UriMouseProcessorProvider(IViewTagAggregatorFactoryService viewTagAggregatorFactoryService, IMessageBoxService messageBoxService) {
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
			this.messageBoxService = messageBoxService;
		}

		public IMouseProcessor GetAssociatedProcessor(IAvaloniaTextView wpfTextView) =>
			wpfTextView.Properties.GetOrCreateSingletonProperty(typeof(UriMouseProcessor), () => new UriMouseProcessor(wpfTextView, viewTagAggregatorFactoryService, messageBoxService));
	}

	sealed class UriMouseProcessor : MouseProcessorBase {
		readonly IAvaloniaTextView wpfTextView;
		readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;
		readonly IMessageBoxService messageBoxService;
		readonly Cursor? origCursor;
		bool hasWrittenCursor;
		static readonly Cursor handCursor = new Cursor(StandardCursorType.Hand);

		public UriMouseProcessor(IAvaloniaTextView wpfTextView, IViewTagAggregatorFactoryService viewTagAggregatorFactoryService, IMessageBoxService messageBoxService) {
			this.wpfTextView = wpfTextView ?? throw new ArgumentNullException(nameof(wpfTextView));
			this.messageBoxService = messageBoxService ?? throw new ArgumentNullException(nameof(messageBoxService));
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService ?? throw new ArgumentNullException(nameof(viewTagAggregatorFactoryService));
			origCursor = wpfTextView.VisualElement.Cursor;
			wpfTextView.VisualElement.AddHandler(InputElement.KeyDownEvent, VisualElement_PreviewKeyDown, RoutingStrategies.Tunnel);
			wpfTextView.VisualElement.AddHandler(InputElement.KeyUpEvent, VisualElement_PreviewKeyUp, RoutingStrategies.Tunnel);
			wpfTextView.Closed += WpfTextView_Closed;
		}

		bool IsControlDown {
			get => isControlDown;
			set {
				if (isControlDown != value) {
					isControlDown = value;
					UpdateCursor(pointerPosition);
				}
			}
		}
		bool isControlDown;
		// Pointer position (view coordinates) while the pointer is over the view
		Point? pointerPosition;

		// Some platforms (X11) report the modifiers as they were before the event, so a Ctrl key event sets the state itself
		void UpdateIsControlDown(KeyEventArgs e, bool isKeyDown) =>
			IsControlDown = e.Key is Key.LeftCtrl or Key.RightCtrl ? isKeyDown : (e.KeyModifiers & KeyModifiers.Control) != 0;
		void VisualElement_PreviewKeyUp(object? sender, KeyEventArgs e) => UpdateIsControlDown(e, false);
		void VisualElement_PreviewKeyDown(object? sender, KeyEventArgs e) => UpdateIsControlDown(e, true);

		IMappingTagSpan<IUrlTag>? GetUriSpan(Point? pointerPosition) {
			if (!IsControlDown || pointerPosition is null)
				return null;
			var loc = MouseLocation.Create(wpfTextView, pointerPosition.Value, insertionPosition: false);
			if (loc.Position.VirtualSpaces > 0)
				return null;
			return UriHelper.GetUri(viewTagAggregatorFactoryService, wpfTextView, loc.Position.Position);
		}

		void UpdateCursor(Point? pointerPosition) {
			var tagSpan = GetUriSpan(pointerPosition);
			if (tagSpan is null) {
				if (hasWrittenCursor) {
					wpfTextView.VisualElement.Cursor = origCursor;
					hasWrittenCursor = false;
				}
			}
			else {
				if (!hasWrittenCursor) {
					wpfTextView.VisualElement.Cursor = handCursor;
					hasWrittenCursor = true;
				}
			}
		}

		public override void PostprocessMouseMove(PointerEventArgs e) {
			pointerPosition = e.GetPosition(wpfTextView.VisualElement);
			UpdateCursor(pointerPosition);
		}

		public override void PostprocessMouseLeave(PointerEventArgs e) => pointerPosition = null;

		public override void PreprocessMouseLeftButtonDown(PointerPressedEventArgs e) {
			if (e.Handled)
				return;
			var tagSpan = GetUriSpan(e.GetPosition(wpfTextView.VisualElement));
			if (tagSpan is null)
				return;
			e.Handled = true;
			_ = StartBrowserAsync(tagSpan.Tag.Url);
		}

		async Task StartBrowserAsync(Uri uri) {
			try {
				if (uri.IsAbsoluteUri) {
					var launcher = TopLevel.GetTopLevel(wpfTextView.VisualElement)?.Launcher;
					if (launcher is null || !await launcher.LaunchUriAsync(uri))
						messageBoxService.Show(dnSpy_Resources.CouldNotStartBrowser);
				}
			}
			catch {
				messageBoxService.Show(dnSpy_Resources.CouldNotStartBrowser);
			}
		}

		void WpfTextView_Closed(object? sender, EventArgs e) {
			wpfTextView.VisualElement.RemoveHandler(InputElement.KeyDownEvent, VisualElement_PreviewKeyDown);
			wpfTextView.VisualElement.RemoveHandler(InputElement.KeyUpEvent, VisualElement_PreviewKeyUp);
			wpfTextView.Closed -= WpfTextView_Closed;
		}
	}
}
