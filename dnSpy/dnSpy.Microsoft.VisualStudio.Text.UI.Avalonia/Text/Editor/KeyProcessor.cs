//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

using Avalonia.Input;

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// Processes the keyboard input of the editor.
	/// </summary>
	/// <remarks>
	/// Export this functionality by using the <see cref="IKeyProcessorProvider"/>.
	/// </remarks>
	public abstract class KeyProcessor {
		/// <summary>
		/// Determines whether this processor should be called for events that have
		/// been handled by earlier <see cref="KeyProcessor"/> objects.
		/// </summary>
		public virtual bool IsInterestedInHandledEvents => false;

		/// <summary>
		/// Handles the KeyDown event while it tunnels to the view, before the view handles it.
		/// </summary>
		/// <param name="args">
		/// Event arguments that describe the event.
		/// </param>
		public virtual void PreviewKeyDown(KeyEventArgs args) {
		}

		/// <summary>
		/// Handles the KeyDown event.
		/// </summary>
		/// <param name="args">
		/// Event arguments that describe the event.
		/// </param>
		public virtual void KeyDown(KeyEventArgs args) {
		}

		/// <summary>
		/// Handles the KeyUp event while it tunnels to the view, before the view handles it.
		/// </summary>
		/// <param name="args">
		/// Event arguments that describe the event.
		/// </param>
		public virtual void PreviewKeyUp(KeyEventArgs args) {
		}

		/// <summary>
		/// Handles the KeyUp event.
		/// </summary>
		/// <param name="args">
		/// Event arguments that describe the event.
		/// </param>
		public virtual void KeyUp(KeyEventArgs args) {
		}

		/// <summary>
		/// Handles the TextInput event while it tunnels to the view, before the view handles it.
		/// </summary>
		/// <param name="args">
		/// Event arguments that describe the event.
		/// </param>
		public virtual void PreviewTextInput(TextInputEventArgs args) {
		}

		/// <summary>
		/// Handles the TextInput event.
		/// </summary>
		/// <param name="args">
		/// Event arguments that describe the event.
		/// </param>
		public virtual void TextInput(TextInputEventArgs args) {
		}
	}
}
