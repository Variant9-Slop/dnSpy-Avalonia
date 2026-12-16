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

using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// Option definition that only applies to <see cref="IAvaloniaTextView"/>s
	/// </summary>
	/// <typeparam name="T">Option type</typeparam>
	public abstract class AvaloniaViewOptionDefinition<T> : EditorOptionDefinition<T> {
		/// <summary>
		/// Constructor
		/// </summary>
		protected AvaloniaViewOptionDefinition() { }

		/// <summary>
		/// Returns true if <paramref name="scope"/> is an <see cref="IAvaloniaTextView"/>
		/// </summary>
		/// <param name="scope">Scope</param>
		/// <returns></returns>
		public override bool IsApplicableToScope(IPropertyOwner scope) => scope is IAvaloniaTextView;
	}
}
