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
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Hex.MEF;

namespace dnSpy.Hex.Editor {
	sealed class HexKeyProcessorCollection {
		readonly WpfHexView wpfHexView;
		readonly Lazy<HexKeyProcessorProvider, IOrderableTextViewRoleMetadata>[] keyProcessorProviders;
		HexKeyProcessor[] keyProcessors;

		public HexKeyProcessorCollection(WpfHexView wpfHexView, Lazy<HexKeyProcessorProvider, IOrderableTextViewRoleMetadata>[] keyProcessorProviders) {
			this.wpfHexView = wpfHexView;
			this.keyProcessorProviders = keyProcessorProviders;
			keyProcessors = Array.Empty<HexKeyProcessor>();
			wpfHexView.Closed += WpfHexView_Closed;
			// Preview handlers run while the event tunnels down to the focused element
			wpfHexView.VisualElement.AddHandler(InputElement.KeyDownEvent, VisualElement_KeyDown, RoutingStrategies.Bubble, true);
			wpfHexView.VisualElement.AddHandler(InputElement.KeyUpEvent, VisualElement_KeyUp, RoutingStrategies.Bubble, true);
			wpfHexView.VisualElement.AddHandler(InputElement.KeyDownEvent, VisualElement_PreviewKeyDown, RoutingStrategies.Tunnel, true);
			wpfHexView.VisualElement.AddHandler(InputElement.KeyUpEvent, VisualElement_PreviewKeyUp, RoutingStrategies.Tunnel, true);
			wpfHexView.VisualElement.AddHandler(InputElement.TextInputEvent, VisualElement_TextInput, RoutingStrategies.Bubble, true);
			wpfHexView.VisualElement.AddHandler(InputElement.TextInputEvent, VisualElement_PreviewTextInput, RoutingStrategies.Tunnel, true);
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
			keyProcessors = Array.Empty<HexKeyProcessor>();
			foreach (var k in array)
				(k as IDisposable)?.Dispose();
		}

		void Reinitialize() {
			CleanUp();
			var list = new List<HexKeyProcessor>();
			foreach (var provider in keyProcessorProviders) {
				if (!wpfHexView.Roles.ContainsAny(provider.Metadata.TextViewRoles))
					continue;
				var keyProcessor = provider.Value.GetAssociatedProcessor(wpfHexView);
				if (keyProcessor is not null)
					list.Add(keyProcessor);
			}
			keyProcessors = list.ToArray();
		}

		void WpfHexView_Closed(object? sender, EventArgs e) {
			CleanUp();
			wpfHexView.Closed -= WpfHexView_Closed;
			wpfHexView.VisualElement.RemoveHandler(InputElement.KeyDownEvent, VisualElement_KeyDown);
			wpfHexView.VisualElement.RemoveHandler(InputElement.KeyUpEvent, VisualElement_KeyUp);
			wpfHexView.VisualElement.RemoveHandler(InputElement.KeyDownEvent, VisualElement_PreviewKeyDown);
			wpfHexView.VisualElement.RemoveHandler(InputElement.KeyUpEvent, VisualElement_PreviewKeyUp);
			wpfHexView.VisualElement.RemoveHandler(InputElement.TextInputEvent, VisualElement_TextInput);
			wpfHexView.VisualElement.RemoveHandler(InputElement.TextInputEvent, VisualElement_PreviewTextInput);
		}
	}
}
