//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

using System;
using Avalonia.Controls.Primitives;

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// Contains an <see cref="IAvaloniaTextView"/> and the margins that surround it,
	/// such as a scrollbar or line number gutter.
	/// </summary>
	public interface IAvaloniaTextViewHost {
		/// <summary>
		/// Closes the text view host and its underlying text view.
		/// </summary>
		/// <exception cref="InvalidOperationException">The text view host is already closed.</exception>
		void Close();

		/// <summary>
		/// Determines whether this text view has been closed.
		/// </summary>
		bool IsClosed { get; }

		/// <summary>
		/// Occurs immediately after closing the text view.
		/// </summary>
		event EventHandler Closed;

		/// <summary>
		/// Gets the <see cref="IAvaloniaTextViewMargin"/> with the given <paramref name="marginName"/> that is attached to an edge of this <see cref="IAvaloniaTextView"/>.
		/// </summary>
		/// <param name="marginName">The name of the <see cref="ITextViewMargin"/>.</param>
		/// <returns>The <see cref="ITextViewMargin"/> with a name that matches <paramref name="marginName"/>.</returns>
		/// <exception cref="ArgumentNullException"><paramref name="marginName"/> is null.</exception>
		IAvaloniaTextViewMargin GetTextViewMargin(string marginName);

		/// <summary>
		/// Gets the <see cref="IAvaloniaTextView"/> that is contained within this <see cref="IAvaloniaTextViewHost"/>.
		/// </summary>
		IAvaloniaTextView TextView { get; }

		/// <summary>
		/// Gets the control for this <see cref="IAvaloniaTextViewHost"/>.
		/// </summary>
		/// <remarks>
		/// Use this property to display the <see cref="IAvaloniaTextViewHost"/> control. It is a
		/// <see cref="TemplatedControl"/>, so it has a background, a border and padding.
		/// </remarks>
		TemplatedControl HostControl { get; }
	}
}
