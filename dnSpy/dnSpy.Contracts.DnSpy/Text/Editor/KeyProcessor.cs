/*
    Copyright (C) 2026 Variant9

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

using Avalonia.Input;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// Handles keyboard and text input events of a text view. The <c>Preview</c> methods are called while
	/// the event tunnels to the text view, the others while it bubbles up from it.
	/// </summary>
	public abstract class KeyProcessor {
		/// <summary>
		/// Constructor
		/// </summary>
		protected KeyProcessor() { }

		/// <summary>
		/// true if it should also be called for events that have already been handled
		/// </summary>
		public virtual bool IsInterestedInHandledEvents => false;

		/// <summary>
		/// Called when a key is pressed (tunneling)
		/// </summary>
		/// <param name="args">Event args</param>
		public virtual void PreviewKeyDown(KeyEventArgs args) { }

		/// <summary>
		/// Called when a key is pressed (bubbling)
		/// </summary>
		/// <param name="args">Event args</param>
		public virtual void KeyDown(KeyEventArgs args) { }

		/// <summary>
		/// Called when a key is released (tunneling)
		/// </summary>
		/// <param name="args">Event args</param>
		public virtual void PreviewKeyUp(KeyEventArgs args) { }

		/// <summary>
		/// Called when a key is released (bubbling)
		/// </summary>
		/// <param name="args">Event args</param>
		public virtual void KeyUp(KeyEventArgs args) { }

		/// <summary>
		/// Called when text is input (tunneling)
		/// </summary>
		/// <param name="args">Event args</param>
		public virtual void PreviewTextInput(TextInputEventArgs args) { }

		/// <summary>
		/// Called when text is input (bubbling)
		/// </summary>
		/// <param name="args">Event args</param>
		public virtual void TextInput(TextInputEventArgs args) { }
	}
}
