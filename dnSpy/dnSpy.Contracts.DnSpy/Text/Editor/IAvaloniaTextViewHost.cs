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

using System;
using Avalonia.Controls.Primitives;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// Hosts an <see cref="IAvaloniaTextView"/> and its margins
	/// </summary>
	public interface IAvaloniaTextViewHost {
		/// <summary>
		/// Closes the host and its text view
		/// </summary>
		void Close();

		/// <summary>
		/// true if it has been closed
		/// </summary>
		bool IsClosed { get; }

		/// <summary>
		/// Raised when it has been closed
		/// </summary>
		event EventHandler Closed;

		/// <summary>
		/// Gets a margin or null if it doesn't exist
		/// </summary>
		/// <param name="marginName">Name of the margin</param>
		/// <returns></returns>
		IAvaloniaTextViewMargin? GetTextViewMargin(string marginName);

		/// <summary>
		/// Gets the text view
		/// </summary>
		IAvaloniaTextView TextView { get; }

		/// <summary>
		/// Gets the control that shows the text view and its margins
		/// </summary>
		TemplatedControl HostControl { get; }
	}
}
