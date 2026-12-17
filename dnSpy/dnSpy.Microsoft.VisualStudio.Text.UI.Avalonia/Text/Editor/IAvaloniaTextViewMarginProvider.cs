//
//  Copyright (c) Microsoft Corporation. All rights reserved.
//  Licensed under the MIT License. See License.txt in the project root for license information.
//

namespace Microsoft.VisualStudio.Text.Editor {
	/// <summary>
	/// Creates an <see cref="IAvaloniaTextViewMargin"/> for a given <see cref="IAvaloniaTextViewHost"/>.
	/// </summary>
	/// <remarks><para>This is a MEF component part, and should be exported with the following attribute:
	/// <code>[Export(typeof(IAvaloniaTextViewMarginProvider))]</code>
	/// Exporters must supply an MarginContainerAttribute, TextViewRoleAttribute,
	/// and NameAttribute.</para>
	/// <para>Exporters should provide one or more OrderAttributes, ContentTypeAttributes, and/or TextViewRoleAttributes.
	/// </para>
	/// <para>Exporters may provide zero or more ReplacesAttributes.</para>
	/// </remarks>
	public interface IAvaloniaTextViewMarginProvider {
		/// <summary>
		/// Creates an <see cref="IAvaloniaTextViewMargin"/> for the given <see cref="IAvaloniaTextViewHost"/>.
		/// </summary>
		/// <param name="wpfTextViewHost">The <see cref="IAvaloniaTextViewHost"/> for which to create the <see cref="IAvaloniaTextViewMargin"/>.</param>
		/// <param name="marginContainer">The margin that will contain the newly-created margin.</param>
		/// <returns>The <see cref="IAvaloniaTextViewMargin"/>.
		/// The value may be null if this <see cref="IAvaloniaTextViewMarginProvider"/> does not participate for this context.</returns>
		IAvaloniaTextViewMargin CreateMargin(IAvaloniaTextViewHost wpfTextViewHost, IAvaloniaTextViewMargin marginContainer);
	}
}
