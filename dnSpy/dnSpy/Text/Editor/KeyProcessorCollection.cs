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
using Avalonia.Input;
using Avalonia.Interactivity;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor {
	sealed class KeyProcessorCollection {
		readonly IAvaloniaTextView wpfTextView;
		readonly Lazy<IKeyProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata>[] keyProcessorProviders;
		KeyProcessor[] keyProcessors;

		public KeyProcessorCollection(IAvaloniaTextView wpfTextView, Lazy<IKeyProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata>[] keyProcessorProviders) {
			this.wpfTextView = wpfTextView;
			this.keyProcessorProviders = keyProcessorProviders;
			keyProcessors = Array.Empty<KeyProcessor>();
			wpfTextView.Closed += WpfTextView_Closed;
			wpfTextView.TextDataModel.ContentTypeChanged += TextDataModel_ContentTypeChanged;
			// Preview handlers run while the event tunnels down to the focused element
			wpfTextView.VisualElement.AddHandler(InputElement.KeyDownEvent, VisualElement_KeyDown, RoutingStrategies.Bubble, true);
			wpfTextView.VisualElement.AddHandler(InputElement.KeyUpEvent, VisualElement_KeyUp, RoutingStrategies.Bubble, true);
			wpfTextView.VisualElement.AddHandler(InputElement.KeyDownEvent, VisualElement_PreviewKeyDown, RoutingStrategies.Tunnel, true);
			wpfTextView.VisualElement.AddHandler(InputElement.KeyUpEvent, VisualElement_PreviewKeyUp, RoutingStrategies.Tunnel, true);
			wpfTextView.VisualElement.AddHandler(InputElement.TextInputEvent, VisualElement_TextInput, RoutingStrategies.Bubble, true);
			wpfTextView.VisualElement.AddHandler(InputElement.TextInputEvent, VisualElement_PreviewTextInput, RoutingStrategies.Tunnel, true);
			Reinitialize();
		}

		void VisualElement_KeyDown(object? sender, KeyEventArgs e) {
			foreach (var keyProcessor in keyProcessors) {
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
					keyProcessor.KeyDown(e);
			}
		}

		void VisualElement_KeyUp(object? sender, KeyEventArgs e) {
			var array = keyProcessors;
			foreach (var keyProcessor in array) {
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
					keyProcessor.KeyUp(e);
			}
		}

		void VisualElement_PreviewKeyDown(object? sender, KeyEventArgs e) {
			var array = keyProcessors;
			foreach (var keyProcessor in array) {
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
					keyProcessor.PreviewKeyDown(e);
			}
		}

		void VisualElement_PreviewKeyUp(object? sender, KeyEventArgs e) {
			var array = keyProcessors;
			foreach (var keyProcessor in array) {
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
					keyProcessor.PreviewKeyUp(e);
			}
		}

		void VisualElement_TextInput(object? sender, TextInputEventArgs e) {
			var array = keyProcessors;
			foreach (var keyProcessor in array) {
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
					keyProcessor.TextInput(e);
			}
		}

		void VisualElement_PreviewTextInput(object? sender, TextInputEventArgs e) {
			var array = keyProcessors;
			foreach (var keyProcessor in array) {
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
					keyProcessor.PreviewTextInput(e);
			}
		}

		void CleanUp() {
			var array = keyProcessors;
			keyProcessors = Array.Empty<KeyProcessor>();
			foreach (var k in array)
				(k as IDisposable)?.Dispose();
		}

		void Reinitialize() {
			CleanUp();
			var list = new List<KeyProcessor>();
			foreach (var provider in keyProcessorProviders) {
				if (!wpfTextView.Roles.ContainsAny(provider.Metadata.TextViewRoles))
					continue;
				if (!wpfTextView.TextDataModel.ContentType.IsOfAnyType(provider.Metadata.ContentTypes))
					continue;
				var keyProcessor = provider.Value.GetAssociatedProcessor(wpfTextView);
				if (keyProcessor is not null)
					list.Add(keyProcessor);
			}
			keyProcessors = list.ToArray();
		}

		void TextDataModel_ContentTypeChanged(object? sender, TextDataModelContentTypeChangedEventArgs e) => Reinitialize();

		void WpfTextView_Closed(object? sender, EventArgs e) {
			CleanUp();
			wpfTextView.Closed -= WpfTextView_Closed;
			wpfTextView.TextDataModel.ContentTypeChanged -= TextDataModel_ContentTypeChanged;
			wpfTextView.VisualElement.RemoveHandler(InputElement.KeyDownEvent, VisualElement_KeyDown);
			wpfTextView.VisualElement.RemoveHandler(InputElement.KeyUpEvent, VisualElement_KeyUp);
			wpfTextView.VisualElement.RemoveHandler(InputElement.KeyDownEvent, VisualElement_PreviewKeyDown);
			wpfTextView.VisualElement.RemoveHandler(InputElement.KeyUpEvent, VisualElement_PreviewKeyUp);
			wpfTextView.VisualElement.RemoveHandler(InputElement.TextInputEvent, VisualElement_TextInput);
			wpfTextView.VisualElement.RemoveHandler(InputElement.TextInputEvent, VisualElement_PreviewTextInput);
		}
	}
}
