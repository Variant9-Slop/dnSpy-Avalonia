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
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// Creates <see cref="IAvaloniaTextView"/>s and <see cref="IAvaloniaTextViewHost"/>s
	/// </summary>
	public interface ITextEditorFactoryService {
		/// <summary>
		/// Creates a text view
		/// </summary>
		/// <param name="viewModel">View model</param>
		/// <param name="roles">Roles</param>
		/// <param name="parentOptions">Parent options</param>
		/// <returns></returns>
		IAvaloniaTextView CreateTextView(ITextViewModel viewModel, ITextViewRoleSet roles, IEditorOptions parentOptions);

		/// <summary>
		/// Creates a text view
		/// </summary>
		/// <param name="dataModel">Data model</param>
		/// <param name="roles">Roles</param>
		/// <param name="parentOptions">Parent options</param>
		/// <returns></returns>
		IAvaloniaTextView CreateTextView(ITextDataModel dataModel, ITextViewRoleSet roles, IEditorOptions parentOptions);

		/// <summary>
		/// Creates a text view
		/// </summary>
		/// <param name="textBuffer">Text buffer</param>
		/// <param name="roles">Roles</param>
		/// <param name="parentOptions">Parent options</param>
		/// <returns></returns>
		IAvaloniaTextView CreateTextView(ITextBuffer textBuffer, ITextViewRoleSet roles, IEditorOptions parentOptions);

		/// <summary>
		/// Creates a text view
		/// </summary>
		/// <param name="textBuffer">Text buffer</param>
		/// <param name="roles">Roles</param>
		/// <returns></returns>
		IAvaloniaTextView CreateTextView(ITextBuffer textBuffer, ITextViewRoleSet roles);

		/// <summary>
		/// Creates a text view with the default roles
		/// </summary>
		/// <param name="textBuffer">Text buffer</param>
		/// <returns></returns>
		IAvaloniaTextView CreateTextView(ITextBuffer textBuffer);

		/// <summary>
		/// Creates a text view with a new text buffer and the default roles
		/// </summary>
		/// <returns></returns>
		IAvaloniaTextView CreateTextView();

		/// <summary>
		/// Creates a text view host
		/// </summary>
		/// <param name="wpfTextView">Text view</param>
		/// <param name="setFocus">true to give the text view keyboard focus</param>
		/// <returns></returns>
		IAvaloniaTextViewHost CreateTextViewHost(IAvaloniaTextView wpfTextView, bool setFocus);

		/// <summary>
		/// Creates a role set
		/// </summary>
		/// <param name="roles">Roles</param>
		/// <returns></returns>
		ITextViewRoleSet CreateTextViewRoleSet(IEnumerable<string> roles);

		/// <summary>
		/// Creates a role set
		/// </summary>
		/// <param name="roles">Roles</param>
		/// <returns></returns>
		ITextViewRoleSet CreateTextViewRoleSet(params string[] roles);

		/// <summary>
		/// Gets an empty role set
		/// </summary>
		ITextViewRoleSet NoRoles { get; }

		/// <summary>
		/// Gets a role set with all predefined roles
		/// </summary>
		ITextViewRoleSet AllPredefinedRoles { get; }

		/// <summary>
		/// Gets the default role set
		/// </summary>
		ITextViewRoleSet DefaultRoles { get; }

		/// <summary>
		/// Raised when a text view has been created
		/// </summary>
		event EventHandler<TextViewCreatedEventArgs> TextViewCreated;
	}
}
