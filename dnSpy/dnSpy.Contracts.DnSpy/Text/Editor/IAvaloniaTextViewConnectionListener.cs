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

using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Contracts.Text.Editor {
	/// <summary>
	/// Called when subject buffers of an <see cref="IAvaloniaTextView"/> are connected or disconnected.
	/// You must <see cref="ExportAttribute"/> this interface with a <see cref="ContentTypeAttribute"/> and
	/// a <see cref="TextViewRoleAttribute"/>.
	/// </summary>
	public interface IAvaloniaTextViewConnectionListener {
		/// <summary>
		/// Called when subject buffers with a matching content type have been connected
		/// </summary>
		/// <param name="textView">Text view</param>
		/// <param name="reason">Reason</param>
		/// <param name="subjectBuffers">Connected buffers</param>
		void SubjectBuffersConnected(IAvaloniaTextView textView, ConnectionReason reason, Collection<ITextBuffer> subjectBuffers);

		/// <summary>
		/// Called when subject buffers with a matching content type have been disconnected
		/// </summary>
		/// <param name="textView">Text view</param>
		/// <param name="reason">Reason</param>
		/// <param name="subjectBuffers">Disconnected buffers</param>
		void SubjectBuffersDisconnected(IAvaloniaTextView textView, ConnectionReason reason, Collection<ITextBuffer> subjectBuffers);
	}
}
