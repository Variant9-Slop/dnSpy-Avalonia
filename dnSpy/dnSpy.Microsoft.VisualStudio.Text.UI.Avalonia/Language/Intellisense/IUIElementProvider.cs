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

using Avalonia.Controls;

namespace Microsoft.VisualStudio.Language.Intellisense {
	/// <summary>
	/// Creates controls that show items, eg. completions in a list or a tooltip. This is a MEF component part,
	/// export it with a NameAttribute, an OrderAttribute and a ContentTypeAttribute.
	/// </summary>
	/// <typeparam name="TItem">Type of the item to show</typeparam>
	/// <typeparam name="TContext">Type of the context the item is shown in</typeparam>
	public interface IUIElementProvider<TItem, TContext> {
		/// <summary>
		/// Creates a control that shows <paramref name="itemToRender"/>
		/// </summary>
		/// <param name="itemToRender">Item to show</param>
		/// <param name="context">Context the item is shown in</param>
		/// <param name="elementType">Kind of control to create</param>
		/// <returns>The control, or null to let the next provider create it</returns>
		Control GetUIElement(TItem itemToRender, TContext context, UIElementType elementType);
	}
}
