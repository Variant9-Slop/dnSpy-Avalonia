//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

using System;
using Avalonia.Controls;

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// Represents margins that are attached to an edge of an <see cref="IAvaloniaTextView"/>.
	/// </summary>
	public interface IAvaloniaTextViewMargin : ITextViewMargin {
		/// <summary>
		/// Gets the <see cref="Control"/> that renders the margin.
		/// </summary>
		/// <exception cref="ObjectDisposedException"> if the margin is disposed.</exception>
		Control VisualElement { get; }
	}
}
