//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// Creates an <see cref="IMouseProcessor"/> for a <see cref="IAvaloniaTextView"/>.
	/// </summary>
	/// <remarks>This is a MEF component part, and should be exported with the following attribute:
	/// [Export(typeof(IMouseProcessorProvider))]
	/// Exporters must supply a NameAttribute, a ContentTypeAttribute, at least one TextViewRoleAttribute, and optionally an OrderAttribute.
	/// </remarks>
	public interface IMouseProcessorProvider {
		/// <summary>
		/// Creates an <see cref="IMouseProcessor"/> for a <see cref="IAvaloniaTextView"/>.
		/// </summary>
		/// <param name="wpfTextView">The <see cref="IAvaloniaTextView"/> for which to create the <see cref="IMouseProcessor"/>.</param>
		/// <returns>The created <see cref="IMouseProcessor"/>.
		/// The value may be null if this <see cref="IMouseProcessorProvider"/> does not wish to participate in the current context.</returns>
		IMouseProcessor GetAssociatedProcessor(IAvaloniaTextView wpfTextView);
	}
}
